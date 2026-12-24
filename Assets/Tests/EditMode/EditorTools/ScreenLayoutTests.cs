using System.Collections.Generic;
using Game.Editor.Ui;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>Texts and touch areas of the windows never overlap or leave their window, on every screen shape.</summary>
    public class ScreenLayoutTests
    {
        private const float Tolerance = 0.5f;

        private readonly UiTestAssets _testAssets = new UiTestAssets();
        private GameObject _canvas;
        private GameObject _screen;

        [SetUp]
        public void SetUp()
        {
            _canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
            UiAssets assets = _testAssets.Create();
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
            [Values("16:9", "20:9", "20:9 with notch", "4:3")] string shape)
        {
            // Canvas units for the 1920 x 1080 reference with match 0.5.
            Vector2 size = shape == "16:9" ? new Vector2(1920f, 1080f)
                : shape == "20:9" ? new Vector2(2147f, 966f)
                : shape == "4:3" ? new Vector2(1662f, 1247f)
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
