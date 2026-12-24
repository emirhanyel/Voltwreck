using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Game.Bootstrap.Audio;
using Game.Bootstrap.Saving;
using Game.Core.Events;
using Game.Editor.Ui;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Upgrades;
using Game.UI.Common;
using Game.UI.Hud;
using Game.UI.Popups;
using Game.UI.Records;
using Game.UI.Results;
using Game.UI.Touch;
using Game.UI.Upgrades;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>
    /// Builds the UI into the real game scene in memory and checks it. The scene is never saved, and
    /// no asset is created: fonts, sprites and channels are stand-ins.
    /// </summary>
    public class UiBuilderTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";

        // Fields that may stay empty. Apply Volt Lab sets the shards and the hull (see VoltLabTests), and
        // Set Up Audio the weapon's channel (see AudioSetupTests).
        private static readonly HashSet<string> Optional = new HashSet<string>
        {
            "VictoryPanel._subtitleLabel",
            "Effects._shards",
            "Player._hull",
            "WeaponPivot._firedChannel",
        };

        private readonly UiTestAssets _testAssets = new UiTestAssets();
        private Transform _canvas;
        private Transform _touch;
        private UiAssets _assets;

        [SetUp]
        public void SetUp()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            _touch = Object.FindAnyObjectByType<TouchInputRouter>(FindObjectsInactive.Include).transform;
            _canvas = _touch.GetComponentInParent<Canvas>(true).rootCanvas.transform;
            _assets = _testAssets.Create();
            UiBuilder.Build(_canvas, _touch, _assets);
        }

        [TearDown]
        public void TearDown()
        {
            // Throws the changed scene away.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _testAssets.DestroyAll();
        }

        [Test]
        public void Build_AssignsEveryReference()
        {
            UiSceneWiring.Apply(_assets);

            var missing = new List<string>();
            foreach (MonoBehaviour behaviour in Object.FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                string space = behaviour.GetType().Namespace ?? string.Empty;
                if (space.StartsWith("Game."))
                {
                    AddMissingReferences(behaviour, missing);
                }
            }

            Assert.IsEmpty(missing, string.Join(", ", missing));
        }

        [Test]
        public void Build_Twice_GivesTheSameScreens_AndKeepsTouchControls()
        {
            int count = _canvas.childCount;

            UiBuilder.Build(_canvas, _touch, _assets);

            Assert.AreEqual(count, _canvas.childCount);
            Assert.AreEqual(_touch, _canvas.GetChild(0));
        }

        [TestCase("_ring", "14152E", "6BE3FF")]
        [TestCase("_knob", "6BE3FF", "4FB4D4")]
        public void Stick_HasTheVoltLabLook_AlsoWhenBuiltTwice(string part, string fill, string outline)
        {
            UiBuilder.Build(_canvas, _touch, _assets);

            RectTransform circle = StickPart(part);
            var image = circle.GetComponent<Image>();
            Assert.AreSame(_assets.CircleFill, image.sprite);
            Assert.AreEqual(fill, ColorUtility.ToHtmlStringRGB(image.color));

            int outlines = 0;
            foreach (Transform child in circle)
            {
                outlines += child.name == UiStickStyler.OutlineName ? 1 : 0;
            }

            Assert.AreEqual(1, outlines);
            var ring = circle.GetChild(0).GetComponent<Image>(); // first, so behind the knob
            Assert.AreEqual(UiStickStyler.OutlineName, ring.name);
            Assert.AreSame(_assets.CircleRing, ring.sprite);
            Assert.AreEqual(outline, ColorUtility.ToHtmlStringRGB(ring.color));
        }

        [Test]
        public void Stick_KeepsItsSizePositionAndInput_AndCatchesNoTouches()
        {
            foreach (Graphic graphic in _touch.GetComponentsInChildren<Graphic>(true))
            {
                Assert.IsFalse(graphic.raycastTarget, graphic.name);
            }

            string built = DescribeStick();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); // as saved
            _touch = Object.FindAnyObjectByType<TouchInputRouter>(FindObjectsInactive.Include).transform;

            Assert.AreEqual(DescribeStick(), built);
        }

        private MonoBehaviour Stick()
        {
            return SerializedWiring.Get<MonoBehaviour>(_touch.GetComponent<TouchInputRouter>(), "_moveStick");
        }

        private RectTransform StickPart(string field)
        {
            return SerializedWiring.Get<RectTransform>(Stick(), field);
        }

        private string DescribeStick()
        {
            RectTransform ring = StickPart("_ring");
            RectTransform knob = StickPart("_knob");
            string text;
            using (var stick = new SerializedObject(Stick()))
            {
                text = $"{stick.FindProperty("_range").floatValue} {stick.FindProperty("_controlPath").stringValue}";
            }

            foreach (RectTransform rect in new[] { ring, knob })
            {
                text += $" | {rect.anchorMin} {rect.anchorMax} {rect.pivot} {rect.anchoredPosition} {rect.sizeDelta} {rect.localScale}";
            }

            return text;
        }

        [Test]
        public void Wiring_Twice_AddsOnePopupSpawner()
        {
            UiSceneWiring.Apply(_assets);
            UiSceneWiring.Apply(_assets);

            Assert.AreEqual(1, Object.FindObjectsByType<ScorePopupSpawner>(FindObjectsSortMode.None).Length);
        }

        [Test]
        public void Hud_OnlyThePauseButtonBlocksTouches()
        {
            Transform hud = _canvas.GetComponentInChildren<HudVisibility>(true).transform;

            foreach (Graphic graphic in hud.GetComponentsInChildren<Graphic>(true))
            {
                Assert.AreEqual(graphic.name == "PauseButton", graphic.raycastTarget, graphic.name);
            }
        }

        [Test]
        public void Wiring_Twice_AddsOneBossDeathSequence()
        {
            UiSceneWiring.Apply(_assets);
            UiSceneWiring.Apply(_assets);

            BossDeathSequence[] found = Object.FindObjectsByType<BossDeathSequence>(FindObjectsSortMode.None);
            Assert.AreEqual(1, found.Length);
            Assert.AreEqual(1, found[0].GetComponentsInChildren<SpriteRenderer>(true).Length);
        }

        // Canvas widths of the 1920 x 1080 reference with match 0.5.
        [TestCase(2147f, TestName = "BossPanel_FitsBetweenTheOtherPanels(20:9)")]
        [TestCase(1967f, TestName = "BossPanel_FitsBetweenTheOtherPanels(20:9 with notch insets)")]
        [TestCase(1920f, TestName = "BossPanel_FitsBetweenTheOtherPanels(16:9)")]
        [TestCase(1662f, TestName = "BossPanel_FitsBetweenTheOtherPanels(4:3)")]
        public void BossPanel_FitsBetweenTheOtherPanels(float width)
        {
            const float MinGap = 20f;
            RectTransform health = HudPanel("HealthPanel");
            RectTransform boss = HudPanel("BossPanel");
            RectTransform score = HudPanel("ScorePanel");
            RectTransform banner = HudPanel("WaveBanner");

            float bossLeft = (width - boss.sizeDelta.x) * 0.5f;
            float healthRight = health.anchoredPosition.x + health.sizeDelta.x;
            float scoreLeft = width + score.anchoredPosition.x - score.sizeDelta.x;

            Assert.Greater(bossLeft - healthRight, MinGap);
            Assert.Greater(scoreLeft - (bossLeft + boss.sizeDelta.x), MinGap);
            Assert.GreaterOrEqual(boss.anchoredPosition.y - boss.sizeDelta.y, banner.anchoredPosition.y, "banner overlap");
        }

        [TestCase(4, false, "WAVE 4", "INCOMING")]
        [TestCase(5, true, "WAVE 5", "BOSS")]
        public void WaveBanner_AnnouncesTheBoss(int number, bool isBoss, string wave, string subtitle)
        {
            WaveBannerView banner = _canvas.GetComponentInChildren<WaveBannerView>(true);

            banner.Show(new WaveInfo(number, 5, isBoss));

            Assert.AreEqual(wave, banner.transform.Find("Wave").GetComponent<TMP_Text>().text);
            Assert.AreEqual(subtitle, banner.transform.Find("Incoming").GetComponent<TMP_Text>().text);
        }

        private RectTransform HudPanel(string name)
        {
            return (RectTransform)_canvas.Find("Hud/" + name);
        }

        [Test]
        public void Wiring_Twice_AddsOneUpgradeManager()
        {
            UiSceneWiring.Apply(_assets);
            UiSceneWiring.Apply(_assets);

            Assert.AreEqual(1, Object.FindObjectsByType<UpgradeManager>(FindObjectsSortMode.None).Length);
        }

        [Test]
        public void UpgradeSelect_HasThreeCards_AndBlocksTouchesBehindIt()
        {
            Transform screen = _canvas.Find("UpgradeSelect");
            UpgradeCardView[] cards = screen.GetComponentsInChildren<UpgradeCardView>(true);

            Assert.AreEqual(3, cards.Length);
            Assert.IsTrue(screen.GetComponent<Graphic>().raycastTarget);
            Assert.IsNotNull(screen.Find("Window/Health").GetComponent<TMP_Text>());
            foreach (UpgradeCardView card in cards)
            {
                Assert.IsTrue(card.GetComponent<Graphic>().raycastTarget, card.name);
            }
        }

        [TestCase(1, 3, 3)]
        [TestCase(0, 2, 2)]
        [TestCase(2, 0, 0)]
        public void UpgradeCard_ShowsTheUpgrade(int stacks, int maxStacks, int expectedPips)
        {
            UpgradeCardView card = _canvas.GetComponentInChildren<UpgradeCardView>(true);

            card.Show(new UpgradeInfo("id", "Other", "Other", null, Color.green, 1, 1));
            card.Show(new UpgradeInfo("id", "Rapid Fire", "+20% fire rate", _assets.Shard, Color.red, stacks, maxStacks));

            Assert.AreEqual("RAPID FIRE", card.transform.Find("Name").GetComponent<TMP_Text>().text);
            Assert.AreEqual("+20% fire rate", card.transform.Find("Description").GetComponent<TMP_Text>().text);
            var icon = card.transform.Find("Badge/Icon").GetComponent<Image>();
            Assert.IsTrue(icon.enabled);
            Assert.AreEqual(_assets.Shard, icon.sprite);
            Assert.AreEqual(Color.red, icon.color);
            Assert.AreEqual(Color.red, card.transform.Find("Pick/Face").GetComponent<Graphic>().color);

            Image[] pips = card.transform.Find("Pips").GetComponentsInChildren<Image>(false);
            Assert.AreEqual(expectedPips, pips.Length);
            for (int i = 0; i < pips.Length; i++)
            {
                Assert.AreEqual(i < stacks, pips[i].color == Color.red, $"diamond {i}");
            }
        }

        [Test]
        public void UpgradeCard_IsTheOnlyRaycastTargetOnIt()
        {
            UpgradeCardView card = _canvas.GetComponentInChildren<UpgradeCardView>(true);

            foreach (Graphic graphic in card.GetComponentsInChildren<Graphic>(true))
            {
                Assert.AreEqual(graphic.gameObject == card.gameObject, graphic.raycastTarget, graphic.name);
            }
        }

        [Test]
        public void UpgradeCard_OnATurkishDevice_HasPlainCapitals()
        {
            UpgradeCardView card = _canvas.GetComponentInChildren<UpgradeCardView>(true);
            CultureInfo previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
                Assert.AreEqual("\u0130", "i".ToUpper(), "the culture must be active");

                card.Show(new UpgradeInfo("id", "Rapid Fire", "+20% fire rate", null, Color.red, 1, 3));
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }

            Assert.AreEqual("RAPID FIRE", card.transform.Find("Name").GetComponent<TMP_Text>().text);
        }

        [Test]
        public void NoText_UsesACasingStyle()
        {
            // TextMesh Pro applies these with the device language.
            const FontStyles Casing = FontStyles.UpperCase | FontStyles.LowerCase | FontStyles.SmallCaps;
            foreach (TMP_Text text in _canvas.GetComponentsInChildren<TMP_Text>(true))
            {
                Assert.AreEqual((FontStyles)0, text.fontStyle & Casing, text.name);
            }
        }

        [Test]
        public void Play_CatchesTaps_WhileItsPictureIsStillHidden()
        {
            Transform play = _canvas.Find("MainMenu/SafeArea/Left/PlayButton");
            var picture = play.Find("Visual").GetComponent<CanvasGroup>();

            Assert.IsTrue(play.GetComponent<Graphic>().raycastTarget);
            Assert.IsNull(play.GetComponent<CanvasGroup>(), "the fade must not be on the touch area");
            Assert.IsNotNull(picture);
            Assert.AreEqual(new Vector2(520f, 160f), ((RectTransform)play).sizeDelta);
        }

        [TestCase("MainMenu/SafeArea/Left/PlayButton")]
        [TestCase("VictoryPanel/Window/Buttons/PlayAgainButton")]
        [TestCase("GameOverPanel/Window/Buttons/RetryButton")]
        [TestCase("GameOverPanel/Window/Buttons/MenuButton")]
        [TestCase("PauseOverlay/SafeArea/Window/ResumeButton")]
        [TestCase("PauseOverlay/SafeArea/Window/RestartButton")]
        [TestCase("PauseOverlay/SafeArea/Window/MenuButton")]
        [TestCase("PauseOverlay/SafeArea/Window/SettingsButton")]
        [TestCase("MainMenu/SafeArea/Left/SettingsButton")]
        [TestCase("SettingsPanel/SafeArea/Window/BackButton")]
        public void Button_HasALipBelowItsFace(string path)
        {
            Transform button = _canvas.Find(path);
            var face = (RectTransform)button.Find("Visual/Face");
            var lip = (RectTransform)button.Find("Visual/Lip");

            Assert.AreEqual(10f, face.offsetMin.y);
            Assert.AreEqual(-10f, lip.offsetMax.y);
            Assert.Less(lip.GetSiblingIndex(), face.GetSiblingIndex(), "behind the face");
            Assert.IsNotNull(button.GetComponent<ButtonPress>());
        }

        [TestCase("PauseOverlay/SafeArea/Window/ResumeButton")]
        [TestCase("PauseOverlay/SafeArea/Window/RestartButton")]
        [TestCase("PauseOverlay/SafeArea/Window/MenuButton")]
        [TestCase("Hud/PauseButton")]
        [TestCase("PauseOverlay/SafeArea/Window/SettingsButton")]
        [TestCase("MainMenu/SafeArea/Left/SettingsButton")]
        [TestCase("SettingsPanel/SafeArea/Window/BackButton")]
        [TestCase("SettingsPanel/SafeArea/Window/MusicRow/Toggle")]
        [TestCase("SettingsPanel/SafeArea/Window/MusicRow/Slider")]
        [TestCase("SettingsPanel/SafeArea/Window/SoundRow/Toggle")]
        [TestCase("SettingsPanel/SafeArea/Window/SoundRow/Slider")]
        public void SmallButtons_KeepTheirTouchSize(string path)
        {
            Rect rect = ((RectTransform)_canvas.Find(path)).rect;

            Assert.GreaterOrEqual(rect.height, 110f);
            Assert.GreaterOrEqual(rect.width, 110f);
        }

        [TestCase("ResumeButton", "RESUME", "FFB040", nameof(UiAssets.ResumeRequested))]
        [TestCase("RestartButton", "RESTART", "6A6FC0", nameof(UiAssets.RestartRequested))]
        [TestCase("SettingsButton", "SETTINGS", "6A6FC0", nameof(UiAssets.SettingsOpenRequested))]
        [TestCase("MenuButton", "MENU", "6A6FC0", nameof(UiAssets.MenuRequested))]
        public void PauseButton_HasItsTextColorAndChannel(string name, string text, string color, string channel)
        {
            Transform button = _canvas.Find("PauseOverlay/SafeArea/Window/" + name);

            Assert.AreEqual(text, button.GetComponentInChildren<TMP_Text>(true).text);
            Assert.AreEqual(color, ColorUtility.ToHtmlStringRGB(button.Find("Visual/Face").GetComponent<Graphic>().color));
            Assert.AreSame(typeof(UiAssets).GetProperty(channel).GetValue(_assets), ChannelOf(button));
        }

        [Test]
        public void PauseRestart_RaisesTheSameChannelAsRetry()
        {
            Assert.AreSame(ChannelOf(_canvas.Find("GameOverPanel/Window/Buttons/RetryButton")),
                ChannelOf(_canvas.Find("PauseOverlay/SafeArea/Window/RestartButton")));
        }

        [Test]
        public void PauseButtons_AreUnderEachOther_InsideTheWindow()
        {
            var window = (RectTransform)_canvas.Find("PauseOverlay/SafeArea/Window");
            float previousBottom = 0f;
            foreach (string name in new[] { "Title", "ResumeButton", "RestartButton", "SettingsButton", "MenuButton" })
            {
                var row = (RectTransform)window.Find(name);
                Assert.Less(row.offsetMax.y, previousBottom, name);
                previousBottom = row.offsetMin.y;
            }

            Assert.Greater(previousBottom, -window.sizeDelta.y);
        }

        [Test]
        public void PauseScreen_ATapOutsideTheWindowResumes_ButNotOneOnTheWindow()
        {
            Transform backdrop = _canvas.Find("PauseOverlay/Backdrop");
            Transform window = _canvas.Find("PauseOverlay/SafeArea/Window");

            Assert.AreSame(_assets.ResumeRequested, ChannelOf(backdrop));
            Assert.IsTrue(backdrop.GetComponent<Graphic>().raycastTarget);
            Assert.Less(backdrop.GetSiblingIndex(), window.parent.GetSiblingIndex(), "behind the window");

            // The window takes the tap, and no parent of it handles a click.
            Assert.IsTrue(window.GetComponent<Graphic>().raycastTarget);
            Assert.IsNull(ExecuteEvents.GetEventHandler<IPointerClickHandler>(window.gameObject));
        }

        [Test]
        public void Settings_AreOnTopOfEverything_AndBlockWhatIsBehind()
        {
            Transform settings = _canvas.Find("SettingsPanel");

            Assert.AreEqual(_canvas.childCount - 1, settings.GetSiblingIndex());
            Assert.IsTrue(settings.GetComponent<Graphic>().raycastTarget);
            Assert.AreSame(_assets.SettingsOpenRequested, ChannelOf(_canvas.Find("MainMenu/SafeArea/Left/SettingsButton")));
            Assert.AreSame(_assets.SettingsCloseRequested, ChannelOf(settings.Find("SafeArea/Window/BackButton")));
        }

        [TestCase("MainMenu/SafeArea/Left/BestScore", RecordKind.Score)]
        [TestCase("MainMenu/SafeArea/Left/BestTime", RecordKind.Time)]
        [TestCase("GameOverPanel/Window/Stats/Score/Record", RecordKind.Score)]
        [TestCase("VictoryPanel/Window/Stats/Score/Record", RecordKind.Score)]
        [TestCase("VictoryPanel/Window/Stats/Time/Record", RecordKind.Time)]
        public void Record_StartsEmpty_AndShowsItsKind(string path, RecordKind kind)
        {
            Transform label = _canvas.Find(path);

            Assert.AreEqual(string.Empty, label.GetComponent<TMP_Text>().text);
            using (var serialized = new SerializedObject(label.GetComponent<RecordLabel>()))
            {
                Assert.AreEqual((int)kind, serialized.FindProperty("_kind").intValue);
            }
        }

        [Test]
        public void GameOver_ShowsNoBestTime()
        {
            Assert.AreEqual(1, _canvas.Find("GameOverPanel").GetComponentsInChildren<RecordLabel>(true).Length);
        }

        [Test]
        public void Wiring_Twice_AddsOneGameSaves_AndTheClicksOfTheSettings()
        {
            UiSceneWiring.Apply(_assets);
            UiSceneWiring.Apply(_assets);

            Assert.AreEqual(1, Object.FindObjectsByType<GameSaves>(FindObjectsSortMode.None).Length);
            using (var audio = new SerializedObject(Object.FindAnyObjectByType<GameAudioEvents>()))
            {
                Assert.AreEqual(3, audio.FindProperty("_uiClicks").arraySize);
            }
        }

        private static VoidEventChannelSO ChannelOf(Transform button)
        {
            return SerializedWiring.Get<VoidEventChannelSO>(button.GetComponent<ButtonChannelRaiser>(), "_channel");
        }

        [TestCase("Hud/HealthPanel")]
        [TestCase("Hud/ScorePanel")]
        [TestCase("Hud/BossPanel/Panel")]
        public void HudPanel_Fades_WithItsOwnCanvasGroup(string path)
        {
            Transform panel = _canvas.Find(path);

            Assert.IsNotNull(panel.GetComponent<HudPanelFader>());
            Assert.IsNull(panel.GetComponent<HealthBarVisibility>(), "it sets the alpha too");
        }

        [Test]
        public void Confetti_IsOnlyOnTheVictoryPanel_BehindTheWindow()
        {
            ConfettiBurst[] bursts = _canvas.GetComponentsInChildren<ConfettiBurst>(true);

            Assert.AreEqual(1, bursts.Length);
            Assert.AreEqual("VictoryPanel", bursts[0].transform.parent.name);
            Assert.Less(bursts[0].transform.GetSiblingIndex(), _canvas.Find("VictoryPanel/Window").GetSiblingIndex());
        }

        [TestCase("PauseOverlay/SafeArea/Window")]
        [TestCase("SettingsPanel/SafeArea/Window")]
        [TestCase("GameOverPanel/Window")]
        [TestCase("VictoryPanel/Window")]
        [TestCase("UpgradeSelect/Window")]
        [TestCase("MainMenu/SafeArea/Left")]
        public void Screen_FitsA20To9Phone(string path)
        {
            Assert.LessOrEqual(((RectTransform)_canvas.Find(path)).sizeDelta.y, 900f);
        }

        [TestCase("GameOverPanel", "FF4D5E")]
        [TestCase("VictoryPanel", "6BE3FF")]
        public void ResultPanel_HasItsBorderColor(string panel, string expected)
        {
            var border = _canvas.Find(panel + "/Window/Border").GetComponent<Graphic>();

            Assert.AreEqual(expected, ColorUtility.ToHtmlStringRGB(border.color));
        }

        private static void AddMissingReferences(MonoBehaviour behaviour, List<string> missing)
        {
            using (var serialized = new SerializedObject(behaviour))
            {
                SerializedProperty property = serialized.GetIterator();
                while (property.NextVisible(true))
                {
                    string field = $"{behaviour.name}.{property.propertyPath}";
                    // "m_" fields come from a Unity base class, like the unused sprites of a slider.
                    if (property.propertyType == SerializedPropertyType.ObjectReference
                        && !property.propertyPath.StartsWith("m_") && property.objectReferenceValue == null
                        && !Optional.Contains(field))
                    {
                        missing.Add(field);
                    }
                }
            }
        }
    }
}
