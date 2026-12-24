using System;
using System.IO;
using Game.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>
    /// The iOS release rules and the checks of the export. Only reads the project's settings: applying them would
    /// change the project.
    /// </summary>
    public class IosSettingsTests
    {
        private const string IconPath = "Assets/_Project/Art/Icon/voltwreck_icon_1024.png";

        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "voltwreck-ios-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_folder);
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(_folder, true);
        }

        [Test]
        public void ReleaseValues_MatchTheAppRecord()
        {
            Assert.AreEqual("com.yelapps.voltwreck", IosSettingsMenu.BundleId);
            Assert.AreEqual("15.0", IosSettingsMenu.MinOsVersion);
        }

        [Test]
        public void Project_IsLandscapeOnly()
        {
            Assert.IsTrue(IosSettingsMenu.IsLandscapeOnly());
        }

        [Test]
        public void ProjectVersion_IsOneAppleAccepts()
        {
            StringAssert.IsMatch(@"^\d+(\.\d+){0,2}$", PlayerSettings.bundleVersion);
        }

        // Apple rejects a 1024 icon with an alpha channel, even if every pixel is opaque.
        [Test]
        public void Icon_Is1024_WithoutAlphaChannel()
        {
            byte[] png = File.ReadAllBytes(IconPath);

            // PNG header: width at byte 16 and height at 20 (big-endian), color type at 25.
            Assert.AreEqual(1024, ReadInt(png, 16));
            Assert.AreEqual(1024, ReadInt(png, 20));
            Assert.AreEqual(2, png[25], "2 = RGB, 6 = RGB with alpha");
        }

        [Test]
        public void ReadOutputPath_FindsTheFolder()
        {
            string[] arguments = { "Unity", "-batchmode", IosExport.OutputArgument, "/build/My Game", "-quit" };

            Assert.AreEqual("/build/My Game", IosExport.ReadOutputPath(arguments));
        }

        [TestCase("-batchmode")]
        [TestCase("-customBuildPath")]
        [TestCase("-customBuildPath", "")]
        [TestCase("-customBuildPath", "-quit")]
        public void ReadOutputPath_WithoutAFolder_Throws(params string[] arguments)
        {
            Assert.Throws<BuildFailedException>(() => IosExport.ReadOutputPath(arguments));
        }

        [TestCase(BuildResult.Failed)]
        [TestCase(BuildResult.Cancelled)]
        [TestCase(BuildResult.Unknown)]
        public void CheckResult_WhenTheBuildDidNotSucceed_Throws(BuildResult result)
        {
            CreateXcodeProject(); // for example left over from an earlier build

            Assert.Throws<BuildFailedException>(() => IosExport.CheckResult(result, 1, _folder));
        }

        [Test]
        public void CheckResult_WithoutTheXcodeProject_Throws()
        {
            Assert.Throws<BuildFailedException>(() => IosExport.CheckResult(BuildResult.Succeeded, 0, _folder));
        }

        [Test]
        public void CheckResult_WithTheXcodeProject_Passes()
        {
            CreateXcodeProject();

            Assert.DoesNotThrow(() => IosExport.CheckResult(BuildResult.Succeeded, 0, _folder));
        }

        private void CreateXcodeProject()
        {
            Directory.CreateDirectory(Path.Combine(_folder, IosExport.XcodeProject));
        }

        private static int ReadInt(byte[] bytes, int start)
        {
            return (bytes[start] << 24) | (bytes[start + 1] << 16) | (bytes[start + 2] << 8) | bytes[start + 3];
        }
    }
}
