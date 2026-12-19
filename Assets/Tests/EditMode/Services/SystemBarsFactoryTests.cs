using Game.Services.Display;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Services
{
    public class SystemBarsFactoryTests
    {
        [TestCase(RuntimePlatform.WindowsEditor)]
        [TestCase(RuntimePlatform.WebGLPlayer)]
        [TestCase(RuntimePlatform.WindowsPlayer)]
        [TestCase(RuntimePlatform.IPhonePlayer)]
        public void PlatformsWithoutSystemBars_GetTheNullImplementation(RuntimePlatform platform)
        {
            ISystemBars bars = SystemBarsFactory.Create(platform);

            Assert.IsInstanceOf<NullSystemBars>(bars);
            Assert.DoesNotThrow(bars.Hide);
        }
    }
}
