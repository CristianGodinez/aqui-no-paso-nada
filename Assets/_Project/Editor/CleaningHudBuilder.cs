using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class CleaningHudBuilder
    {
        internal static void Upgrade(PrototypeHud previous, StainCounter stains, ToolInventory tools, ToolCleaningController cleaning)
        {
            var bindings = new SerializedObject(previous);
            T Read<T>(string name) where T : Object => (T)bindings.FindProperty(name).objectReferenceValue;
            TrashCounter trash = Read<TrashCounter>("counter");
            PlayerInteractor interactor = Read<PlayerInteractor>("interactor");
            CursorCapture cursor = Read<CursorCapture>("cursor");
            TMP_Text trashLabel = Read<TMP_Text>("counterLabel");
            TMP_Text prompt = Read<TMP_Text>("promptLabel");
            TMP_Text result = Read<TMP_Text>("resultLabel");
            GameObject cursorPanel = Read<GameObject>("cursorReleasedPanel");
            GameObject hud = previous.gameObject;
            hud.SetActive(false);
            Object.DestroyImmediate(previous);
            hud.name = "HUD Hito 2";
            TMP_Text crosshair = hud.transform.Find("Mira").GetComponent<TMP_Text>();
            crosshair.alignment = TextAlignmentOptions.MidlineGeoAligned;
            RectTransform header = (RectTransform)hud.transform.Find("Cabecera");
            header.sizeDelta = new Vector2(760f, 260f);
            TMP_Text milestone = header.Find("Hito").GetComponent<TMP_Text>();
            milestone.text = "HITO 2 · LIMPIEZA LOCALIZADA";
            milestone.rectTransform.anchoredPosition = new Vector2(24f, -215f);
            TMP_Text stainLabel = PrototypeHudBuilder.CreateText("Manchas", header, "MANCHAS LIMPIAS  0 / 2",
                new Vector2(0f, 1f), new Vector2(24f, -112f), new Vector2(700f, 42f), 26f, TextAlignmentOptions.Left);
            TMP_Text toolLabel = PrototypeHudBuilder.CreateText("Herramienta", header, string.Empty,
                new Vector2(0f, 1f), new Vector2(24f, -163f), new Vector2(700f, 42f), 25f, TextAlignmentOptions.Left);

            var center = new Vector2(0.5f, 0.5f);
            GameObject progress = PrototypeHudBuilder.CreatePanel("Progreso de mancha", hud.transform, center, center,
                new Vector2(0f, -145f), new Vector2(650f, 85f), new Color(0.06f, 0.1f, 0.09f, 0.94f));
            TMP_Text progressLabel = PrototypeHudBuilder.CreateText("Porcentaje", progress.transform, string.Empty,
                center, new Vector2(0f, 14f), new Vector2(630f, 40f), 24f, TextAlignmentOptions.Center, center);
            GameObject bar = PrototypeHudBuilder.CreatePanel("Fondo de barra", progress.transform, new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(600f, 14f), new Color(0.22f, 0.27f, 0.24f));
            GameObject fillObject = PrototypeHudBuilder.CreatePanel("Avance", bar.transform, Vector2.zero, Vector2.zero,
                Vector2.zero, Vector2.zero, new Color(0.25f, 0.95f, 0.66f));
            RectTransform fill = (RectTransform)fillObject.transform;
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(0f, 1f);
            fill.offsetMin = fill.offsetMax = Vector2.zero;
            progress.SetActive(false);
            RectTransform footer = (RectTransform)hud.transform.Find("Controles");
            footer.sizeDelta = new Vector2(1840f, 76f);
            TMP_Text controls = footer.GetComponentInChildren<TMP_Text>();
            controls.rectTransform.sizeDelta = new Vector2(1800f, 60f);
            controls.fontSize = 22f;
            controls.text = "WASD · Mouse · Shift   |   1 Bolsa   2 Esponja   3 Trapeador   |   E Recoger   |   Mantén clic para limpiar   |   Esc Cursor";
            cursorPanel.transform.SetAsLastSibling();
            hud.AddComponent<CleaningHud>().Configure(trash, stains, tools, cleaning, interactor, cursor,
                trashLabel, stainLabel, toolLabel, prompt, progressLabel, result, fill, progress, cursorPanel, crosshair);
            hud.SetActive(true);
        }
    }
}
