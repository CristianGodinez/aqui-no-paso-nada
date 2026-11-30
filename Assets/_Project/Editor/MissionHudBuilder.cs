using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AquiNoPasoNada.Editor
{
    internal static class MissionHudBuilder
    {
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Color Background = new Color(0.04f, 0.09f, 0.08f, 0.97f);

        internal static void Upgrade(CleaningHud baseHud, MissionManager mission, MissionNotifications notifications,
            MissionTutorial tutorial, MissionSession session, FurnitureCarryController carry, PrototypeInput input, Camera camera)
        {
            GameObject root = baseHud.gameObject;
            root.SetActive(false);
            root.name = "HUD Contrato 01";
            if (root.GetComponent<GraphicRaycaster>() == null)
                root.AddComponent<GraphicRaycaster>();
            RectTransform header = (RectTransform)root.transform.Find("Cabecera");
            header.sizeDelta = new Vector2(620f, 205f);
            TMP_Text title = header.Find("Título").GetComponent<TMP_Text>();
            title.fontSize = 27f;
            title.rectTransform.sizeDelta = new Vector2(575f, 44f);
            PositionText(header.Find("Contador").GetComponent<TMP_Text>(), -56f, 21f);
            PositionText(header.Find("Manchas").GetComponent<TMP_Text>(), -90f, 21f);
            TMP_Text furniture = header.Find("Hito").GetComponent<TMP_Text>();
            PositionText(furniture, -124f, 21f);
            PositionText(header.Find("Herramienta").GetComponent<TMP_Text>(), -161f, 20f);
            root.transform.Find("Mira").GetComponent<TMP_Text>().alignment = TextAlignmentOptions.MidlineGeoAligned;
            TMP_Text controls = root.transform.Find("Controles").GetComponentInChildren<TMP_Text>();
            controls.fontSize = 21f;
            controls.text = "WASD · Mouse · Shift Correr · Espacio Saltar · Ctrl Agacharse\n1 Bolsa  2 Esponja  3 Trapeador · E Recoger / Colocar / Soltar · Clic Limpiar · Tab Objetivos · Esc Cursor";

            GameObject progress = Panel("Progreso general", root.transform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-30f, -30f), new Vector2(290f, 112f));
            TMP_Text overall = Text("Porcentaje general", progress.transform, string.Empty, Vector2.zero, new Vector2(270f, 104f), 28f);
            GameObject phone = Panel("Notificación de Beto", root.transform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-30f, -160f), new Vector2(470f, 205f));
            TMP_Text notification = Text("Mensaje de Beto", phone.transform, string.Empty, Vector2.zero, new Vector2(425f, 180f), 23f);
            GameObject tutorialPanel = Panel("Tutorial contextual", root.transform, new Vector2(0f, 0f), Vector2.zero,
                new Vector2(30f, 118f), new Vector2(1200f, 72f));
            TMP_Text instructions = Text("Indicación tutorial", tutorialPanel.transform, string.Empty, Vector2.zero,
                new Vector2(1150f, 62f), 23f);
            TMP_Text direction = PrototypeHudBuilder.CreateText("Dirección del destino", root.transform, string.Empty,
                new Vector2(1f, 0f), new Vector2(-30f, 130f), new Vector2(600f, 50f), 25f,
                TextAlignmentOptions.Right, new Vector2(1f, 0f));

            GameObject objectives = Panel("Panel de objetivos", root.transform, Center, Center, Vector2.zero, new Vector2(960f, 550f));
            TMP_Text objectivesText = Text("Lista de objetivos", objectives.transform, string.Empty, Vector2.zero,
                new Vector2(870f, 485f), 27f);
            objectives.SetActive(false);
            GameObject results = Panel("Pantalla de resultados", root.transform, Center, Center, Vector2.zero, new Vector2(1180f, 760f));
            results.GetComponent<Image>().raycastTarget = true;
            TMP_Text resultText = Text("Resumen del contrato", results.transform, string.Empty, new Vector2(0f, 70f),
                new Vector2(1070f, 540f), 28f);
            Button restart = Button("Reiniciar misión", results.transform, new Vector2(-230f, -285f));
            Button home = Button("Volver al inicio", results.transform, new Vector2(230f, -285f));
            results.SetActive(false);
            GameObject homePanel = Panel("Inicio provisional", root.transform, Center, Center, Vector2.zero, new Vector2(1120f, 680f));
            homePanel.GetComponent<Image>().raycastTarget = true;
            Text("Inicio", homePanel.transform, "AQUÍ NO PASÓ NADA\n\nEl departamento quedó limpio.\nPuedes repetir el contrato o consultar sus resultados.",
                new Vector2(0f, 70f), new Vector2(1000f, 350f), 32f);
            Button homeRestart = Button("Repetir contrato", homePanel.transform, new Vector2(-230f, -225f));
            Button back = Button("Ver resultados", homePanel.transform, new Vector2(230f, -225f));
            homePanel.SetActive(false);

            var bindings = new MissionHudView
            {
                Title = title, OverallProgress = overall, FurnitureCount = furniture,
                ObjectivesText = objectivesText, ResultsText = resultText, NotificationText = notification,
                TutorialText = instructions, DestinationText = direction, ObjectivesPanel = objectives,
                ResultsPanel = results, HomePanel = homePanel, NotificationPanel = phone, TutorialPanel = tutorialPanel,
                RestartButton = restart, HomeButton = home, ResultsButton = back, HomeRestartButton = homeRestart
            };
            root.AddComponent<MissionHud>().Configure(mission, notifications, tutorial, session, carry, input, camera, baseHud, bindings);
            root.SetActive(true);
            var events = new GameObject("EventSystem misión");
            events.SetActive(false);
            events.AddComponent<EventSystem>();
            events.AddComponent<InputSystemUIInputModule>().UnassignActions();
            events.SetActive(true);
        }

        private static void PositionText(TMP_Text text, float y, float fontSize)
        {
            text.rectTransform.anchoredPosition = new Vector2(24f, y);
            text.rectTransform.sizeDelta = new Vector2(575f, 33f);
            text.fontSize = fontSize;
        }

        private static GameObject Panel(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            return PrototypeHudBuilder.CreatePanel(name, parent, anchor, pivot, position, size, Background);
        }

        private static TMP_Text Text(string name, Transform parent, string value, Vector2 position, Vector2 size, float fontSize)
        {
            TMP_Text text = PrototypeHudBuilder.CreateText(name, parent, value, Center, position, size, fontSize,
                TextAlignmentOptions.Center, Center);
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
        }

        private static Button Button(string label, Transform parent, Vector2 position)
        {
            GameObject root = PrototypeHudBuilder.CreatePanel(label, parent, Center, Center, position,
                new Vector2(385f, 80f), new Color(0.09f, 0.45f, 0.34f));
            Image graphic = root.GetComponent<Image>();
            graphic.raycastTarget = true;
            Button button = root.AddComponent<Button>();
            button.targetGraphic = graphic;
            Text(label + " texto", root.transform, label, Vector2.zero, new Vector2(365f, 70f), 27f);
            return button;
        }
    }
}
