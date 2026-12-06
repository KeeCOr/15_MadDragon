using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MedievalRTS.UI
{
    public static class MobileUiFactory
    {
        private static readonly Dictionary<string, Sprite> ChromeSprites = new();

        internal static Sprite LoadChrome(string name)
        {
            if (ChromeSprites.TryGetValue(name, out var cached)) return cached;
            var texture = Resources.Load<Texture2D>("MadDragonArt/Ui/" + name);
            if (texture == null) return null;
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(32, 32, 32, 32));
            sprite.name = "MadDragonChrome_" + name;
            ChromeSprites[name] = sprite;
            return sprite;
        }

        public static GameObject CreatePanel(GameObject parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.AddComponent<Image>().color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return go;
        }

        public static GameObject CreatePaintedPanel(GameObject parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var panel = CreatePanel(parent, name, anchorMin, anchorMax, offsetMin, offsetMax, Color.white);
            var image = panel.GetComponent<Image>();
            image.sprite = LoadChrome("panel_dark");
            image.type = Image.Type.Sliced;
            return panel;
        }

        public static Text CreateLabel(GameObject parent, string name, Font font, string text, int fontSize, Color color, TextAnchor alignment)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var label = go.AddComponent<Text>();
            label.font = font;
            label.text = text;
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = alignment;
            label.raycastTarget = false;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 10;
            label.resizeTextMaxSize = fontSize;
            var rt = label.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(8f, 4f);
            rt.offsetMax = new Vector2(-8f, -4f);
            return label;
        }

        public static Button CreateButton(GameObject parent, string name, Font font, string label, Color color, System.Action onClick, bool outlined = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var image = go.AddComponent<Image>();
            // Existing painted metal/cloth artwork belongs to this game's art kit.
            // A quiet charcoal frame distinguishes navigation from the blue commit action.
            var quiet = outlined || color == MobileHudTheme.SecondaryButton;
            var chromeName = quiet ? "panel_dark" : color == MobileHudTheme.Good ? "button_gold"
                : color == MobileHudTheme.Danger ? "button_red" : "button_blue";
            var chrome = LoadChrome(chromeName);
            image.sprite = chrome;
            image.type = chrome != null ? Image.Type.Sliced : Image.Type.Simple;
            image.color = chrome != null ? Color.white : (outlined ? new Color(color.r, color.g, color.b, 0.18f) : color);
            if (outlined && chrome == null)
            {
                // Navigation/alternatives keep the same palette but use a quiet outlined frame.
                CreatePanel(go, "EdgeTop", new Vector2(0,1), Vector2.one, new Vector2(0,-2), Vector2.zero, color).GetComponent<Image>().raycastTarget = false;
                CreatePanel(go, "EdgeBottom", Vector2.zero, new Vector2(1,0), Vector2.zero, new Vector2(0,2), color).GetComponent<Image>().raycastTarget = false;
                CreatePanel(go, "EdgeLeft", Vector2.zero, new Vector2(0,1), Vector2.zero, new Vector2(2,0), color).GetComponent<Image>().raycastTarget = false;
                CreatePanel(go, "EdgeRight", new Vector2(1,0), Vector2.one, new Vector2(-2,0), Vector2.zero, color).GetComponent<Image>().raycastTarget = false;
            }
            var button = go.AddComponent<Button>();
            var states = button.colors;
            states.normalColor = Color.white;
            states.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            states.pressedColor = new Color(.75f, .78f, .82f, 1f);
            states.selectedColor = Color.white;
            states.disabledColor = new Color(.55f, .55f, .55f, .65f);
            button.colors = states;
            button.onClick.AddListener(() => onClick?.Invoke());
            var text = CreateLabel(go, "Label", font, label, MobileHudTheme.ButtonFont, Color.white, TextAnchor.MiddleCenter);
            text.rectTransform.offsetMin = new Vector2(20f, 10f);
            text.rectTransform.offsetMax = new Vector2(-20f, -10f);
            return button;
        }

        public static void SetRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = sizeDelta;
        }
    }
}
