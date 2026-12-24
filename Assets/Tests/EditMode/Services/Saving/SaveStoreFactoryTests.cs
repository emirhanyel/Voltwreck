using Game.Services.Saving;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Services.Saving
{
    public class SaveStoreFactoryTests
    {
        // In the Editor even WebGLPlayer must not reach the browser code: its functions only exist in a build.
        [TestCase(RuntimePlatform.WindowsEditor)]
        [TestCase(RuntimePlatform.Android)]
        [TestCase(RuntimePlatform.WebGLPlayer)]
        public void Create_InTheEditor_AlwaysUsesPlayerPrefs(RuntimePlatform platform)
        {
            Assert.IsInstanceOf<PlayerPrefsSaveStore>(SaveStoreFactory.Create(platform));
        }
    }
}
