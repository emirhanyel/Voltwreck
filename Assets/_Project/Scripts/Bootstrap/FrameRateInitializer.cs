using Game.Services.Performance;
using UnityEngine;
using UnityEngine.Scripting;

// No scene uses a type from this assembly, so without this the build's code stripping could skip it
// and the startup method below would never run.
[assembly: AlwaysLinkAssembly]

namespace Game.Bootstrap
{
    /// <summary>Applies <see cref="FrameRatePolicy"/> once at startup, before the first scene loads.</summary>
    public static class FrameRateInitializer
    {
        // RuntimeInitializeOnLoadMethod: Unity calls this by itself, so no scene object is needed.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply()
        {
            if (FrameRatePolicy.TryGetTarget(Application.platform, out int frameRate))
            {
                Application.targetFrameRate = frameRate;
            }
        }
    }
}
