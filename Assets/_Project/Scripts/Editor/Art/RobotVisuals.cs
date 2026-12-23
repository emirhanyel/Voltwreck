using System;
using Game.Editor.Ui;
using Game.Gameplay.Enemies;
using UnityEngine;

namespace Game.Editor.Art
{
    /// <summary>
    /// The parts every robot's look is made of. A new part gets its starting values; an existing one only gets its
    /// references repaired, so manual tuning survives.
    /// </summary>
    internal static class RobotVisuals
    {
        public const string VisualName = "Visual";
        public const string MuzzleName = "Muzzle";
        public const string ShadowName = "Shadow";
        public const string OverlayName = "Telegraph";
        public const float ShadowScale = 1.5f;

        // Slightly further from the camera: that puts it below the player's ring, which has the same order.
        private static readonly Vector3 ShadowOffset = new Vector3(0.05f, -0.2f, 0.01f);

        /// <summary>Swaps in a new sprite with its order and no tint. Returns false if it was already there.</summary>
        public static bool SetSprite(SpriteRenderer renderer, Sprite sprite, int order)
        {
            if (renderer.sprite == sprite)
            {
                return false;
            }

            // Leaving Tiled mode, Unity multiplies the tiled size into the scale, and with it into the collider.
            Vector3 scale = renderer.transform.localScale;
            renderer.drawMode = SpriteDrawMode.Simple;
            renderer.transform.localScale = scale;
            renderer.sprite = sprite;
            renderer.color = Color.white;
            renderer.sortingOrder = order;
            return true;
        }

        /// <summary>The child with this name and a sprite, created if missing.</summary>
        public static SpriteRenderer GetOrAddSprite(Transform parent, string name, Sprite sprite, Material material, int order)
        {
            Transform child = GetOrAddChild(parent, name, Vector3.zero);
            SpriteRenderer renderer = GetOrAdd<SpriteRenderer>(child.gameObject);
            renderer.sharedMaterial = material;
            SetSprite(renderer, sprite, order);
            return renderer;
        }

        /// <summary>The child with this name, created at <paramref name="position"/> if missing.</summary>
        public static Transform GetOrAddChild(Transform parent, string name, Vector3 position)
        {
            Transform child = parent.Find(name);
            if (child == null)
            {
                child = new GameObject(name) { layer = parent.gameObject.layer }.transform;
                child.SetParent(parent, false);
                child.localPosition = position;
            }

            return child;
        }

        /// <summary>A shadow under the robot. A child of the root, which never rotates, so its offset stays put.</summary>
        public static void AddShadow(Transform root, Sprite sprite, Material material, float scale)
        {
            bool isNew = root.Find(ShadowName) == null;
            Transform shadow = GetOrAddSprite(root, ShadowName, sprite, material, SpriteOrder.ShadowAndRing).transform;
            if (isNew)
            {
                shadow.localPosition = ShadowOffset;
                shadow.localScale = new Vector3(scale, scale, 1f);
            }
        }

        /// <summary>The scale owner and the spawn pop-in, on the enemy's root.</summary>
        public static VisualScaler AddScaling(GameObject root, Transform visual)
        {
            VisualScaler scaler = GetOrAdd<VisualScaler>(root);
            SerializedWiring.Set(scaler, "_visual", visual);
            SerializedWiring.Set(GetOrAdd<SpawnPopIn>(root), "_scaler", scaler);
            return scaler;
        }

        /// <summary>The colored copy of the sprite that <see cref="TelegraphCue"/> fades in.</summary>
        public static SpriteRenderer AddTelegraph(GameObject root, SpriteRenderer visual, VisualScaler scaler, Material material)
        {
            SpriteRenderer overlay = GetOrAddSprite(visual.transform, OverlayName, visual.sprite, material, visual.sortingOrder);
            overlay.transform.localPosition = new Vector3(0f, 0f, -0.01f); // in front of the sprite with the same order
            overlay.enabled = false;

            TelegraphCue cue = GetOrAdd<TelegraphCue>(root);
            SerializedWiring.Set(cue, "_renderer", visual);
            SerializedWiring.Set(cue, "_overlay", overlay);
            SerializedWiring.Set(cue, "_scaler", scaler);
            return overlay;
        }

        public static SpriteRenderer FindVisual(GameObject root)
        {
            Transform visual = root.transform.Find(VisualName);
            if (visual == null || !visual.TryGetComponent(out SpriteRenderer renderer))
            {
                throw new InvalidOperationException($"'{root.name}' has no '{VisualName}' child with a SpriteRenderer.");
            }

            return renderer;
        }

        public static T GetOrAdd<T>(GameObject go) where T : Component
        {
            return go.TryGetComponent(out T component) ? component : go.AddComponent<T>();
        }
    }
}
