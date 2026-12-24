using System.Collections.Generic;
using System.Reflection;
using Game.Core.Events;
using Game.Editor.Ui;
using Game.UI.Common;
using Game.UI.Settings;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>The settings screen as Rebuild UI makes it, driven like a player would.</summary>
    public class SettingsScreenTests
    {
        private readonly UiTestAssets _testAssets = new UiTestAssets();
        private readonly List<float> _music = new List<float>();
        private readonly List<float> _sfx = new List<float>();
        private readonly List<AudioSettingsInfo> _saved = new List<AudioSettingsInfo>();
        private int _clicks;
        private UiAssets _assets;
        private GameObject _canvas;
        private GameObject _eventSystem;
        private SettingsView _view;

        [SetUp]
        public void SetUp()
        {
            _music.Clear();
            _sfx.Clear();
            _saved.Clear();
            _clicks = 0;
            _assets = _testAssets.Create();
            _canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
            UiSettingsBuilder.Build(_canvas.transform, new UiElements(_assets), _assets);
            _view = _canvas.GetComponentInChildren<SettingsView>();

            // EditMode tests don't get Unity's messages.
            foreach (VolumeRowView row in _canvas.GetComponentsInChildren<VolumeRowView>())
            {
                Invoke(row, "Awake");
                Invoke(row, "OnEnable");
            }

            Invoke(_view, "Awake");
            Invoke(_view, "OnEnable");
            _assets.MusicVolumeChanged.OnEventRaised += _music.Add;
            _assets.SfxVolumeChanged.OnEventRaised += _sfx.Add;
            _assets.AudioSettingsChanged.OnEventRaised += _saved.Add;
            _assets.UiClicked.OnEventRaised += () => _clicks++;
            _assets.AudioSettingsLoaded.Raise(AudioSettingsInfo.Default);
        }

        [TearDown]
        public void TearDown()
        {
            Invoke(_view, "OnDisable");
            Invoke(_view, "OnDestroy");
            if (_eventSystem != null)
            {
                Invoke(_eventSystem.GetComponent<EventSystem>(), "OnDisable");
                Object.DestroyImmediate(_eventSystem);
            }

            Object.DestroyImmediate(_canvas);
            _testAssets.DestroyAll();
        }

        [Test]
        public void Loading_ShowsTheValues_AndRaisesNothing()
        {
            _assets.AudioSettingsLoaded.Raise(new AudioSettingsInfo(true, 0.5f, false, 0.25f));

            Assert.AreEqual("50%", Text("MusicRow/Percent"));
            Assert.AreEqual("ON", Text("MusicRow/Toggle/Visual/Face/Label"));
            Assert.AreEqual("25%", Text("SoundRow/Percent"));
            Assert.AreEqual("OFF", Text("SoundRow/Toggle/Visual/Face/Label"));
            Assert.AreEqual(0, _music.Count + _sfx.Count + _saved.Count + _clicks);
        }

        [Test]
        public void OpenAndClose_ShowAndHideIt()
        {
            var group = _view.GetComponent<CanvasGroup>();
            Assert.IsFalse(group.blocksRaycasts);

            _assets.SettingsOpenRequested.Raise();
            Assert.AreEqual(1f, group.alpha);
            Assert.IsTrue(group.interactable && group.blocksRaycasts);

            _assets.SettingsCloseRequested.Raise();
            Assert.AreEqual(0f, group.alpha);
            Assert.IsFalse(group.interactable || group.blocksRaycasts);
            Assert.AreEqual(0, _saved.Count, "nothing changed");
        }

        [Test]
        public void DraggingMusic_IsHeardOnEveryStep_AndSavedOnRelease_WithoutAClick()
        {
            _assets.SettingsOpenRequested.Raise();
            VolumeSlider slider = Slider("MusicRow");

            Press(slider);
            slider.value = 15f;
            slider.value = 10f;
            Assert.AreEqual(0.25f, _music[_music.Count - 1], "half the slider, squared");
            Assert.AreEqual(0.5625f, _music[_music.Count - 2]);
            Assert.AreEqual("50%", Text("MusicRow/Percent"));
            Assert.AreEqual(0, _saved.Count, "not while dragging");

            Release(slider);
            Assert.AreEqual(1, _saved.Count);
            Assert.AreEqual(0.5f, _saved[0].MusicVolume, "linear");
            Assert.AreEqual(1f, _saved[0].SfxVolume);
            Assert.AreEqual(0, _clicks);
            Assert.AreEqual(0, _sfx.Count);
        }

        [Test]
        public void ReleasingSound_ClicksOnce_AfterTheVolumeWasSet()
        {
            _assets.SettingsOpenRequested.Raise();
            VolumeSlider slider = Slider("SoundRow");
            float levelAtClick = -1f;
            _assets.UiClicked.OnEventRaised += () => levelAtClick = _sfx[_sfx.Count - 1];

            Press(slider);
            slider.value = 10f;
            Assert.AreEqual(0, _clicks);
            Release(slider);

            Assert.AreEqual(1, _clicks);
            Assert.AreEqual(0.25f, levelAtClick);
            Assert.AreEqual(1, _saved.Count);
            Assert.AreEqual(0.5f, _saved[0].SfxVolume);
        }

        [Test]
        public void ArrowKeys_MoveAndSaveEachStep_ButNotAtTheEnd()
        {
            _assets.SettingsOpenRequested.Raise();
            VolumeSlider slider = Slider("SoundRow");

            Move(slider, MoveDirection.Right);
            Assert.AreEqual(0, _saved.Count + _clicks, "already at 100%");

            Move(slider, MoveDirection.Left);
            Assert.AreEqual("95%", Text("SoundRow/Percent"));
            Assert.AreEqual(1, _saved.Count);
            Assert.AreEqual(1, _clicks);
        }

        [Test]
        public void TurningOff_IsSilent_KeepsTheSlider_AndSaves()
        {
            _assets.AudioSettingsLoaded.Raise(new AudioSettingsInfo(true, 0.5f, true, 0.5f));

            Toggle("MusicRow").isOn = false;
            CollectionAssert.AreEqual(new[] { 0f }, _music);
            Assert.AreEqual("50%", Text("MusicRow/Percent"));
            Assert.IsFalse(_saved[0].IsMusicOn);
            Assert.AreEqual(0.5f, _saved[0].MusicVolume);

            Toggle("MusicRow").isOn = true;
            CollectionAssert.AreEqual(new[] { 0f, 0.25f }, _music);
            Assert.AreEqual(2, _saved.Count);
            Assert.AreEqual(2, _clicks);
        }

        [Test]
        public void MovingTheSlider_TurnsItBackOn()
        {
            _assets.AudioSettingsLoaded.Raise(new AudioSettingsInfo(true, 1f, false, 1f));
            _assets.SettingsOpenRequested.Raise();

            Slider("SoundRow").value = 10f;

            Assert.IsTrue(Toggle("SoundRow").isOn);
            Assert.AreEqual("ON", Text("SoundRow/Toggle/Visual/Face/Label"));
            CollectionAssert.AreEqual(new[] { 0.25f }, _sfx);
            Assert.AreEqual(0, _clicks, "the toggle was not pressed");
        }

        [Test]
        public void ClosingDuringADrag_Saves_AndLettingGoDoesNotClick()
        {
            _assets.SettingsOpenRequested.Raise();
            VolumeSlider slider = Slider("SoundRow");
            Press(slider);
            slider.value = 10f;

            _assets.SettingsCloseRequested.Raise();
            Assert.AreEqual(1, _saved.Count);
            Release(slider);

            Assert.AreEqual(1, _saved.Count);
            Assert.AreEqual(0, _clicks);
        }

        // On a phone the app can be closed in the background, so letting go of the slider may never come.
        [Test]
        public void PausingTheApp_InTheMiddleOfADrag_SavesOnce()
        {
            _assets.SettingsOpenRequested.Raise();
            VolumeSlider slider = Slider("MusicRow");
            Press(slider);
            slider.value = 10f;

            Invoke(_view, "OnApplicationPause", false);
            Assert.AreEqual(0, _saved.Count, "not when coming back");
            Invoke(_view, "OnApplicationPause", true);
            Assert.AreEqual(1, _saved.Count);
            Assert.AreEqual(0.5f, _saved[0].MusicVolume);

            Release(slider);
            Assert.AreEqual(1, _saved.Count, "nothing new to save");
        }

        [Test]
        public void Closing_SelectsTheButtonItWasOpenedWith()
        {
            _eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            Invoke(_eventSystem.GetComponent<EventSystem>(), "OnEnable");
            var opener = new GameObject("Opener", typeof(RectTransform), typeof(Button));
            opener.transform.SetParent(_canvas.transform, false);
            UiSelection.Select(opener.transform);
            Assert.AreEqual(opener, UiSelection.Current);

            _assets.SettingsOpenRequested.Raise();
            Assert.AreEqual(Toggle("MusicRow").gameObject, UiSelection.Current);
            _assets.SettingsCloseRequested.Raise();

            Assert.AreEqual(opener, UiSelection.Current);
        }

        [Test]
        public void Navigation_NeverLeavesTheWindow()
        {
            Transform window = Find(string.Empty);
            Selectable[] items = window.GetComponentsInChildren<Selectable>();

            Assert.AreEqual(5, items.Length);
            foreach (Selectable item in items)
            {
                Assert.AreEqual(Navigation.Mode.Explicit, item.navigation.mode, item.name);
                Assert.IsTrue(item.FindSelectableOnUp().transform.IsChildOf(window));
                Assert.IsTrue(item.FindSelectableOnDown().transform.IsChildOf(window));
                Assert.IsNull(item.FindSelectableOnLeft());
                Assert.IsNull(item.FindSelectableOnRight());
            }
        }

        private Transform Find(string path)
        {
            Transform window = _view.transform.Find("SafeArea/Window");
            return path.Length == 0 ? window : window.Find(path);
        }

        private string Text(string path)
        {
            // SetText keeps its result only as characters, so ask for the parsed text.
            var label = Find(path).GetComponent<TMP_Text>();
            label.ForceMeshUpdate(true);
            return label.GetParsedText();
        }

        private VolumeSlider Slider(string row)
        {
            return Find(row).GetComponentInChildren<VolumeSlider>();
        }

        private Toggle Toggle(string row)
        {
            return Find(row).GetComponentInChildren<Toggle>();
        }

        private static void Press(VolumeSlider slider)
        {
            slider.OnPointerDown(new PointerEventData(null) { button = PointerEventData.InputButton.Left });
        }

        private static void Release(VolumeSlider slider)
        {
            slider.OnPointerUp(new PointerEventData(null) { button = PointerEventData.InputButton.Left });
        }

        private static void Move(VolumeSlider slider, MoveDirection direction)
        {
            slider.OnMove(new AxisEventData(null) { moveDir = direction });
        }

        private static void Invoke(object target, string message, params object[] arguments)
        {
            target.GetType().GetMethod(message, BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(target, arguments);
        }
    }
}
