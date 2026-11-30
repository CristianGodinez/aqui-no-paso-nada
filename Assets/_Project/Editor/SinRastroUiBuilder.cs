using AquiNoPasoNada.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.Editor
{
    internal static class SinRastroUiBuilder
    {
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        internal static readonly Color Ink = new Color(0.07f, 0.16f, 0.16f, 1f);
        internal static readonly Color Card = new Color(0.13f, 0.27f, 0.27f, 1f);
        internal static readonly Color Accent = new Color(0.73f, 0.32f, 0.18f, 1f);
        internal static void Create()
        {
            var root=new GameObject("SinRastro · aplicación",typeof(RectTransform)); root.SetActive(false);
            root.AddComponent<SinRastroApp>().Configure(SinRastroShell.Build(root,false)); root.SetActive(true);
        }
        internal static GameObject Panel(string name, Transform parent, Vector2 position, Vector2 size, Color color, bool blocks = false)
        {
            GameObject panel = PrototypeHudBuilder.CreatePanel(name, parent, Center, Center, position, size, color);
            panel.GetComponent<Image>().raycastTarget = blocks; return panel;
        }
        internal static TMP_Text Text(string name, Transform parent, string text, Vector2 position, Vector2 size, float fontSize,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            TMP_Text label = PrototypeHudBuilder.CreateText(name, parent, text, Center, position, size, fontSize, alignment, Center);
            label.textWrappingMode = TextWrappingModes.Normal; return label;
        }
        internal static Button Button(string name, string label, Transform parent, Vector2 position, Vector2 size)
        {
            GameObject root = Panel(name, parent, position, size, Accent, true);
            Button button = root.AddComponent<Button>(); button.targetGraphic = root.GetComponent<Image>();
            ColorBlock colors = button.colors; colors.disabledColor = new Color(0.35f, 0.4f, 0.39f, 0.65f); button.colors = colors;
            Text(name + " texto", root.transform, label, Vector2.zero, size - new Vector2(16f, 8f), 23f); return button;
        }
    }
}
