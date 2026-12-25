using System.Collections.Generic;
using Game.Core.Events;
using Game.Editor.Ui;
using Game.UI.Records;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>Texts and touch areas of the windows never overlap or leave their window, on every screen shape.</summary>
    public class ScreenLayoutTests
    {
        private const float Tolerance = 0.5f;
        private const string FontFolder = "Assets/_Project/Art/Fonts/";
        private const int LongScore = 999999;
        private const int LongTimeTenths = 35999; // 59:59.9

        private readonly UiTestAssets _testAssets = new UiTestAssets();
        private GameObject _canvas;
        private GameObject _screen;

        [SetUp]
        public void SetUp()
        {
            _canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
            UiAssets assets = _testAssets.Create();
            // The real fonts, because their line height and width decide whether a text shrinks.
            assets.TitleFont = LoadFont("Orbitron-Black SDF");
            assets.HeadingFont = LoadFont("Orbitron-Bold SDF");
            assets.NumberFont = LoadFont("Rajdhani-Bold SDF");
            assets.BodyFont = LoadFont("Rajdhani-SemiBold SDF");
            UiBuilder.BuildWindows(_canvas.transform, new UiElements(assets), assets);
            _screen = new GameObject("Screen", typeof(RectTransform));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_canvas);
            Object.DestroyImmediate(_screen);
            _testAssets.DestroyAll();
        }

        [Test]
        public void Content_StaysInsideAndApart(
            [Values("PauseOverlay/SafeArea/Window", "GameOverPanel/Window", "VictoryPanel/Window",
                "MainMenu/SafeArea/Left", "SettingsPanel/SafeArea/Window")] string path,
            [Values("16:9", "20:9", "20:9 with notch", "19.5:9 with notch", "4:3")] string shape)
        {
            // Canvas units for the 1920 x 1080 reference with match 0.5.
            Vector2 size = shape == "16:9" ? new Vector2(1920f, 1080f)
                : shape == "20:9" ? new Vector2(2147f, 966f)
                : shape == "4:3" ? new Vector2(1662f, 1247f)
                : shape == "19.5:9 with notch" ? new Vector2(1882f, 926f) // the safe area of an iPhone
                : new Vector2(1967f, 966f);
            var window = (RectTransform)_canvas.transform.Find(path);
            Assert.IsNotNull(window, path);
            var screen = (RectTransform)_screen.transform;
            screen.sizeDelta = size;
            window.SetParent(screen, false);
            Transform unusedHints = window.Find("DesktopHints"); // the menu shows only one of the two
            if (unusedHints != null)
            {
                unusedHints.gameObject.SetActive(false);
            }

            var names = new List<string>();
            var rects = new List<Rect>();
            Collect(window, names, rects);
            Assert.Greater(rects.Count, 4);
            Rect bounds = WorldRect(window);
            Assert.IsTrue(Contains(WorldRect(screen), bounds), "the window must fit the screen");
            for (int i = 0; i < rects.Count; i++)
            {
                Assert.IsTrue(Contains(bounds, rects[i]), $"{names[i]} {rects[i]} leaves {bounds}");
                for (int j = 0; j < i; j++)
                {
                    Assert.IsFalse(Overlap(rects[i], rects[j]), $"{names[i]} {rects[i]} overlaps {names[j]} {rects[j]}");
                }
            }
        }

        [TestCase("GameOverPanel", "Score", RecordKind.Score)]
        [TestCase("VictoryPanel", "Score", RecordKind.Score)]
        [TestCase("VictoryPanel", "Time", RecordKind.Time)]
        public void Record_KeepsItsFullSize_AndIsSmallerThanTheValue(string panel, string stat, RecordKind kind)
        {
            Transform cell = _canvas.transform.Find($"{panel}/Window/Stats/{stat}");
            var record = cell.Find("Record").GetComponent<TMP_Text>();
            var value = cell.Find("Value").GetComponent<TMP_Text>();
            var best = new RunRecords(LongScore, LongTimeTenths);
            var newBest = new RunRecords(LongScore, LongTimeTenths, isNewBestScore: true, isNewBestTime: true);

            float bestSize = RenderedSize(record, RecordText.Of(best, kind, "BEST "));
            float newBestSize = RenderedSize(record, RecordText.Of(newBest, kind, "BEST "));
            float valueSize = RenderedSize(value, kind == RecordKind.Time ? "59:59.9" : "999,999");

            Assert.AreEqual(UiTheme.RecordSize, bestSize, 0.1f, "a long record must not shrink");
            Assert.AreEqual(UiTheme.RecordSize, newBestSize, 0.1f);
            Assert.GreaterOrEqual(bestSize, 40f, "too small on a 6.4 inch phone");
            Assert.LessOrEqual(bestSize, valueSize * 0.8f, "the value of this run must stand out");
            Assert.AreEqual(RenderedSize(value, "0"), valueSize, 0.1f, "a long value must not shrink");
        }

        [TestCase("GameOverPanel/Window/Stats/Score/Record")]
        [TestCase("VictoryPanel/Window/Stats/Score/Record")]
        [TestCase("VictoryPanel/Window/Stats/Time/Record")]
        public void NewRecord_HasItsOwnColor(string path)
        {
            using (var label = new SerializedObject(_canvas.transform.Find(path).GetComponent<RecordLabel>()))
            {
                Assert.AreEqual(UiTheme.MutedLight, label.FindProperty("_color").colorValue);
                Assert.AreEqual(UiTheme.Orange, label.FindProperty("_newBestColor").colorValue);
            }
        }

        [TestCase("GameOverPanel/Window")]
        [TestCase("VictoryPanel/Window")]
        public void ResultWindow_StaysAboveTheHomeBarOfAnIPhone(string path)
        {
            // 2532 x 1170 pixels is 979 canvas units high; the home bar takes 63 pixels, 53 units.
            // The result windows are centered on the whole screen, not on the safe area.
            float height = ((RectTransform)_canvas.transform.Find(path)).sizeDelta.y;

            Assert.GreaterOrEqual((979f - height) * 0.5f, 53f);
        }

        private static TMP_FontAsset LoadFont(string name)
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontFolder + name + ".asset");
            Assert.IsNotNull(font, name);
            return font;
        }

        // The size after auto-sizing, which is what the player sees.
        private static float RenderedSize(TMP_Text text, string content)
        {
            text.text = content;
            text.ForceMeshUpdate(true, true);
            Assert.AreEqual(content.Length, text.textInfo.characterCount, "the text was not laid out");
            return text.fontSize;
        }

        // Every text and touch area. A label inside a button belongs to the button.
        private static void Collect(Transform parent, List<string> names, List<Rect> rects)
        {
            foreach (Transform child in parent)
            {
                if (!child.gameObject.activeSelf)
                {
                    continue;
                }

                // The logo is one block: its two lines are set tighter than their text boxes on purpose.
                bool isLogo = child.Find("Volt") != null;
                if (isLogo || (child.TryGetComponent(out Graphic graphic) && (graphic is TMP_Text || graphic.raycastTarget)))
                {
                    names.Add(parent.name + "/" + child.name);
                    rects.Add(WorldRect((RectTransform)child));
                    continue;
                }

                Collect(child, names, rects);
            }
        }

        private static Rect WorldRect(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        private static bool Contains(Rect outer, Rect inner)
        {
            return inner.xMin >= outer.xMin - Tolerance && inner.xMax <= outer.xMax + Tolerance
                && inner.yMin >= outer.yMin - Tolerance && inner.yMax <= outer.yMax + Tolerance;
        }

        private static bool Overlap(Rect a, Rect b)
        {
            return a.xMin < b.xMax - Tolerance && b.xMin < a.xMax - Tolerance
                && a.yMin < b.yMax - Tolerance && b.yMin < a.yMax - Tolerance;
        }
    }
}
