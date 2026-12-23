using System;
using System.Collections.Generic;
using Game.Gameplay.Flow;
using Game.UI.Touch;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Editor.Ui
{
    /// <summary>
    /// Menu command that rebuilds the whole UI of the open game scene from code: sprites, channels, popup
    /// prefab, hierarchy and references. It doesn't save the scene, so the result can be checked first.
    /// </summary>
    public static class UiBuilderMenu
    {
        private const string MenuPath = "Voltwreck/Rebuild UI";
        private const string Title = "Rebuild UI";

        [MenuItem(MenuPath)]
        private static void Rebuild()
        {
            TouchInputRouter touch = UnityEngine.Object.FindAnyObjectByType<TouchInputRouter>(FindObjectsInactive.Include);
            if (touch == null || UnityEngine.Object.FindAnyObjectByType<GameManager>(FindObjectsInactive.Include) == null)
            {
                EditorUtility.DisplayDialog(Title, "Open the Sandbox scene first.", "OK");
                return;
            }

            List<string> missing = UiAssetLoader.FindMissingFonts();
            if (missing.Count > 0)
            {
                EditorUtility.DisplayDialog(Title,
                    "Create these font assets first (Window > TextMeshPro > Font Asset Creator):\n\n"
                    + string.Join("\n", missing), "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog(Title,
                "This replaces everything under the Canvas except TouchControls. Manual changes there are lost.\n"
                + "The joystick only gets its sprites and colors.\n\n"
                + "The scene is not saved, so you can check the result first.", "Rebuild", "Cancel"))
            {
                return;
            }

            try
            {
                UiAssets assets = UiAssetLoader.Load();
                UiBuilder.Build(touch.GetComponentInParent<Canvas>(true).rootCanvas.transform, touch.transform, assets);
                UiSceneWiring.Apply(assets);
                AssetDatabase.SaveAssets();
                Debug.Log("UI rebuilt. Check it, then save the scene.");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog(Title,
                    "Failed, see the Console. The scene may be half built: reopen it without saving.", "OK");
            }
            finally
            {
                EditorSceneManager.MarkSceneDirty(touch.gameObject.scene);
            }
        }

        // Grayed out during Play mode, where scene changes would be lost.
        [MenuItem(MenuPath, true)]
        private static bool CanRebuild()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }
    }
}
