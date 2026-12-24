using Game.Bootstrap.Saving;
using Game.Services.Saving;
using NUnit.Framework;
using UnityEditor;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>
    /// Keeps tests that play the real scene away from the player's saved data. Call <see cref="Use"/> in SetUp of
    /// every such test, and <see cref="Remove"/> after leaving Play mode.
    /// </summary>
    internal static class SceneSaveStore
    {
        public static MemorySaveStore Use()
        {
            // With a domain reload, entering Play mode would forget the store and use the real PlayerPrefs.
            Assert.IsTrue(EditorSettings.enterPlayModeOptionsEnabled
                && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0,
                "Domain reload must stay off, or this test would touch the saved data.");
            var store = new MemorySaveStore();
            GameSaves.StoreOverride = store;
            return store;
        }

        public static void Remove()
        {
            GameSaves.StoreOverride = null;
        }
    }
}
