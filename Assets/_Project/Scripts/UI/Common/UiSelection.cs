using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI.Common
{
    /// <summary>Sets which button keyboard and gamepad Submit (Enter, Space, A) presses.</summary>
    public static class UiSelection
    {
        /// <summary>The selected object, or null.</summary>
        public static GameObject Current =>
            EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;

        /// <summary>Selects an object.</summary>
        public static void Select(Component target)
        {
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(target.gameObject);
            }
        }

        /// <summary>Clears the selection if it is on the panel or inside it, so a hidden button is never pressed.</summary>
        public static void ClearInside(Transform panel)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return;
            }

            GameObject selected = eventSystem.currentSelectedGameObject;
            if (selected != null && selected.transform.IsChildOf(panel))
            {
                eventSystem.SetSelectedGameObject(null);
            }
        }
    }
}
