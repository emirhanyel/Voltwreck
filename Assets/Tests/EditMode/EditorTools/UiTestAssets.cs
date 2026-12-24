using System;
using System.Collections.Generic;
using System.Reflection;
using Game.Editor.Ui;
using Game.UI.Popups;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>Stand-ins for the assets of the UI, in memory.</summary>
    internal sealed class UiTestAssets
    {
        private readonly List<Object> _created = new List<Object>();

        /// <summary>Gives every property of UiAssets a stand-in, so a new one can't be forgotten here.</summary>
        public UiAssets Create()
        {
            var assets = new UiAssets();
            foreach (PropertyInfo property in typeof(UiAssets).GetProperties())
            {
                property.SetValue(assets, CreateStandIn(property.PropertyType));
            }

            return assets;
        }

        public void DestroyAll()
        {
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        private Object CreateStandIn(Type type)
        {
            if (type == typeof(TMP_FontAsset))
            {
                return TMP_Settings.defaultFontAsset;
            }

            if (type == typeof(Material))
            {
                return TMP_Settings.defaultFontAsset.material;
            }

            if (type == typeof(ScorePopup))
            {
                var popup = UiBuilder.CreateScorePopup(TMP_Settings.defaultFontAsset).GetComponent<ScorePopup>();
                _created.Add(popup.gameObject);
                return popup;
            }

            Object created = type == typeof(Sprite)
                ? Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), Vector2.zero)
                : (Object)ScriptableObject.CreateInstance(type);
            _created.Add(created);
            return created;
        }
    }
}
