using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.Editor
{
    internal static class PrototypeHudBuilder
    {
        internal static void Create(TrashCounter counter, PlayerInteractor interactor, CursorCapture cursor)
        {
            var hud = new GameObject("HUD Hito 1", typeof(RectTransform));
            hud.SetActive(false);
            Canvas canvas = hud.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = hud.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Color ink = new Color(0.06f, 0.1f, 0.09f, 0.94f);
            GameObject header = CreatePanel("Cabecera", hud.transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(30f, -30f), new Vector2(700f, 160f), ink);
            CreateText("Título", header.transform, "AQUÍ NO PASÓ NADA", new Vector2(0f, 1f),
                new Vector2(24f, -14f), new Vector2(650f, 50f), 32f, TextAlignmentOptions.Left);
            TMP_Text count = CreateText("Contador", header.transform, "BASURA RECOGIDA  0 / 1", new Vector2(0f, 1f),
                new Vector2(24f, -66f), new Vector2(650f, 42f), 26f, TextAlignmentOptions.Left);
            CreateText("Hito", header.transform, "HITO 1 · HABITACIÓN DE PRUEBA", new Vector2(0f, 1f),
                new Vector2(24f, -112f), new Vector2(650f, 32f), 18f, TextAlignmentOptions.Left);

            CreateText("Mira", hud.transform, "+", new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(40f, 40f), 30f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));
            TMP_Text prompt = CreateText("Interacción", hud.transform, string.Empty, new Vector2(0.5f, 0.5f),
                new Vector2(0f, -70f), new Vector2(800f, 55f), 30f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));
            TMP_Text result = CreateText("Resultado", hud.transform, string.Empty, new Vector2(0.5f, 0.3f),
                Vector2.zero, new Vector2(1000f, 100f), 28f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));

            GameObject footer = CreatePanel("Controles", hud.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 28f), new Vector2(1500f, 76f), ink);
            CreateText("Ayuda", footer.transform, "WASD  Caminar    ·    Mouse  Mirar    ·    Shift  Correr    ·    E  Recoger    ·    Esc  Liberar cursor",
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1460f, 60f), 23f,
                TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));

            GameObject released = CreatePanel("Cursor liberado", hud.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(900f, 240f), ink);
            CreateText("Reanudar", released.transform, "CURSOR LIBERADO\nHaz clic en Game para continuar.", new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(850f, 200f), 32f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));
            released.SetActive(false);

            hud.AddComponent<PrototypeHud>().Configure(counter, interactor, cursor, count, prompt, result, released);
            hud.SetActive(true);
        }

        internal static GameObject CreatePanel(string name, Transform parent, Vector2 anchor, Vector2 pivot,
            Vector2 position, Vector2 size, Color color)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = (RectTransform)panel.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Image image = panel.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return panel;
        }

        internal static TMP_Text CreateText(string name, Transform parent, string value, Vector2 anchor,
            Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment, Vector2? pivot = null)
        {
            var textObject = new GameObject(name, typeof(RectTransform));
            RectTransform rect = (RectTransform)textObject.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot ?? new Vector2(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            TextMeshProUGUI label = textObject.AddComponent<TextMeshProUGUI>();
            label.font = TMP_Settings.defaultFontAsset;
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = Color.white;
            label.raycastTarget = false;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.text = value;
            return label;
        }
    }
}
