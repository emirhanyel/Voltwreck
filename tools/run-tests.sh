#!/usr/bin/env bash
# Runs the Unity Test Framework tests in batchmode and prints a pass/fail summary (for CI).
#
# Usage:  UNITY_PATH=/path/to/Unity ./tools/run-tests.sh [editmode|playmode]
# Results: TestResults/<EditMode|PlayMode>.xml (NUnit 3 format)
# Exit codes: 0 = all tests passed, 2 = test failures, 1 = setup or Unity error.
set -euo pipefail

platform_arg="${1:-editmode}"
case "$platform_arg" in
  editmode) test_platform="EditMode" ;;
  playmode) test_platform="PlayMode" ;;
  *) echo "ERROR: unknown platform '$platform_arg' (use editmode or playmode)" >&2; exit 1 ;;
esac

if [[ -z "${UNITY_PATH:-}" ]]; then
  echo "ERROR: UNITY_PATH is not set. Point it at the Unity editor executable." >&2
  exit 1
fi
if [[ ! -x "$UNITY_PATH" && ! -f "$UNITY_PATH" ]]; then
  echo "ERROR: UNITY_PATH points to '$UNITY_PATH', which does not exist." >&2
  exit 1
fi

project_path="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
if [[ -f "$project_path/Temp/UnityLockfile" ]]; then
  echo "ERROR: Temp/UnityLockfile exists: the Unity Editor seems to have this project open." >&2
  exit 1
fi

results_dir="$project_path/TestResults"
results_file="$results_dir/$test_platform.xml"
mkdir -p "$results_dir"
rm -f "$results_file"

echo "Running $test_platform tests with $UNITY_PATH"
# No -quit: -runTests exits on its own.
set +e
"$UNITY_PATH" -batchmode -projectPath "$project_path" -runTests -testPlatform "$test_platform" \
  -testResults "$results_file" -logFile -
unity_exit=$?
set -e

echo
if [[ ! -f "$results_file" ]]; then
  echo "No results file was produced (Unity exit code $unity_exit). Check the log above." >&2
  exit 1
fi

# Read an attribute from the root <test-run> element without needing an XML tool on the runner.
attr() {
  grep -o "<test-run [^>]*" "$results_file" | head -n 1 | grep -o " $1=\"[^\"]*\"" | cut -d'"' -f2
}

echo "==== $test_platform: $(attr result) ===="
echo "Total $(attr total) | Passed $(attr passed) | Failed $(attr failed) | Skipped $(attr skipped)"
grep -o "<test-case [^>]*result=\"Failed\"[^>]*" "$results_file" \
  | grep -o ' fullname="[^"]*"' | cut -d'"' -f2 | sed 's/^/  FAILED /' || true
echo "Results: $results_file"

exit "$unity_exit"
