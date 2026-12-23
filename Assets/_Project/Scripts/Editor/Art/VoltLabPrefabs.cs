using Game.Editor.Enemies;
using Game.Editor.Ui;
using Game.Gameplay.Combat;
using Game.Gameplay.Enemies;
using UnityEngine;

namespace Game.Editor.Art
{
    /// <summary>Puts the Volt Lab look on the contents of the enemy and bullet prefabs. Safe to repeat.</summary>
    internal static class VoltLabPrefabs
    {
        public static void SetUpChaser(GameObject root, VoltLabAssets assets)
        {
            SpriteRenderer body = RobotVisuals.FindVisual(root);
            RobotVisuals.SetSprite(body, assets.ChaserBody, SpriteOrder.Enemy);
            SpriteRenderer blade = RobotVisuals.GetOrAddSprite(body.transform, "Blade", assets.ChaserBlade,
                body.sharedMaterial, SpriteOrder.EnemyLower);
            RobotVisuals.GetOrAdd<BladeSpin>(blade.gameObject);

            RobotVisuals.AddShadow(root.transform, assets.Shadow, body.sharedMaterial, RobotVisuals.ShadowScale);
            RobotVisuals.AddScaling(root, body.transform);
            SetFlash(root, body, blade);
        }

        public static void SetUpGunner(GameObject root, VoltLabAssets assets)
        {
            if (SetUpTelegraphed(root, assets.Gunner, assets))
            {
                RobotVisuals.FindVisual(root).transform.Find(RobotVisuals.MuzzleName).localPosition = VoltLabScene.GunTip;
            }
        }

        public static void SetUpCharger(GameObject root, VoltLabAssets assets)
        {
            SetUpTelegraphed(root, assets.Charger, assets);
        }

        public static void SetUpBoss(GameObject root, VoltLabAssets assets)
        {
            SpriteRenderer visual = RobotVisuals.FindVisual(root);
            if (RobotVisuals.SetSprite(visual, assets.Boss, SpriteOrder.Boss))
            {
                visual.transform.localScale = Vector3.one;
            }

            BossAssetFactory.WireVisuals(root, assets.Shadow, assets.TelegraphOverlay);
        }

        /// <summary>The cast radius is a separate number, so scaling the sprite doesn't change what a bullet hits.</summary>
        public static void SetUpBullet(GameObject root, Sprite sprite, float scale, int order)
        {
            if (RobotVisuals.SetSprite(root.GetComponent<SpriteRenderer>(), sprite, order))
            {
                root.transform.localScale = new Vector3(scale, scale, 1f);
            }
        }

        // Returns true the first time, when the sprite is new.
        private static bool SetUpTelegraphed(GameObject root, Sprite sprite, VoltLabAssets assets)
        {
            SpriteRenderer visual = RobotVisuals.FindVisual(root);
            bool isNew = RobotVisuals.SetSprite(visual, sprite, SpriteOrder.Enemy);
            RobotVisuals.AddShadow(root.transform, assets.Shadow, visual.sharedMaterial, RobotVisuals.ShadowScale);
            SetFlash(root, visual, RobotVisuals.AddTelegraph(root, visual,
                RobotVisuals.AddScaling(root, visual.transform), assets.TelegraphOverlay));
            return isNew;
        }

        private static void SetFlash(GameObject root, params SpriteRenderer[] renderers)
        {
            SerializedWiring.Set(root.GetComponent<HitFlash>(), "_renderers", renderers);
        }
    }
}
