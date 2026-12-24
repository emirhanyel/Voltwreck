using Game.Services.Saving;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Saves
{
    /// <summary>Deletes the settings and records saved by the Editor's Play mode on this computer, to test a fresh start.</summary>
    internal static class ClearSavedDataMenu
    {
        private const string MenuPath = "Voltwreck/Saves/Clear Saved Data";

        [MenuItem(MenuPath)]
        private static void Clear()
        {
            if (EditorUtility.DisplayDialog("Clear Saved Data",
                "This deletes the audio settings, the best score and the best time saved on this computer. "
                + "Phones and browsers keep theirs.\n\nIt can't be undone.", "Delete", "Cancel"))
            {
                SaveKeys.Clear(new PlayerPrefsSaveStore());
                Debug.Log("Saved data cleared.");
            }
        }

        // Grayed out during Play mode, where the running game still shows the old values.
        [MenuItem(MenuPath, true)]
        private static bool CanClear()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }
    }
}
