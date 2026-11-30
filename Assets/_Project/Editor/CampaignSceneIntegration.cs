using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class CampaignSceneIntegration
    {
        internal static void Install()
        {
            var scene = EditorSceneManager.OpenScene(MissionRevisionGenerator.ScenePath);
            if (Object.FindAnyObjectByType<CampaignMissionBridge>() != null) return;
            MissionHud hud = Object.FindAnyObjectByType<MissionHud>();
            var root = new GameObject("Integración de campaña · SinRastro"); root.SetActive(false);
            var extras = new GameObject("Extras opcionales de Beto");
            extras.transform.SetParent(root.transform, false);
            BonusObjectives tracker = extras.AddComponent<BonusObjectives>();
            BonusPickup[] items = new BonusPickup[3];
            string[] ids = { "usb-tesis", "credencial", "celular" };
            string[] titles = { "USB de la tesis", "Credencial de Beto", "Celular de Beto" };
            Vector3[] positions = { new Vector3(-2.55f, 0.80f, -2.55f), new Vector3(3.6f, 0.79f, -3.57f), new Vector3(-3.65f, 0.55f, 1.75f) };
            for (int index = 0; index < 3; index++)
            {
                var item = new GameObject("Extra · " + titles[index]); item.transform.SetParent(extras.transform, false); item.transform.position = positions[index];
                BoxCollider collider = item.AddComponent<BoxCollider>(); collider.size = new Vector3(0.25f, 0.09f, 0.3f); collider.center = Vector3.up * 0.045f;
                RevisionGeometry.Box("Objeto personal", item.transform, new Vector3(0f, 0.025f, 0f), new Vector3(0.2f, 0.05f, 0.27f),
                    index == 0 ? RevisionGeometry.Teal : index == 1 ? RevisionGeometry.White : RevisionGeometry.Dark, false);
                RevisionGeometry.Box("Marca dorada del extra", item.transform, new Vector3(0f, 0.055f, 0f), new Vector3(0.16f, 0.008f, 0.18f),
                    RevisionGeometry.Material("PapelMostaza", new Color(0.83f, 0.57f, 0.16f)), false);
                RevisionGeometry.Label("Identidad del extra", item.transform, index == 0 ? "USB" : index == 1 ? "ID" : "BETO", new Vector3(0f, 0.061f, 0f),
                    new Vector2(0.18f, 0.14f), 0.6f, Color.black, new Vector3(90f, 0f, 0f));
                items[index] = item.AddComponent<BonusPickup>(); items[index].Configure(ids[index], titles[index], tracker);
            }
            tracker.Configure(items); extras.SetActive(false);
            var view = new SerializedObject(hud).FindProperty("view");
            GameObject results = (GameObject)view.FindPropertyRelative("ResultsPanel").objectReferenceValue;
            var panel = PrototypeHudBuilder.CreatePanel("Encargos opcionales", hud.transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(30f, -253f), new Vector2(690f, 118f), SinRastroUiBuilder.Ink);
            TMP_Text label = SinRastroUiBuilder.Text("Lista de extras", panel.transform, string.Empty, Vector2.zero, new Vector2(660f, 106f), 20f);
            UnityEngine.UI.Button claim = SinRastroUiBuilder.Button("Cobrar contrato", "Cobrar recompensa", results.transform, new Vector2(0f, -190f), new Vector2(440f, 60f));
            claim.gameObject.SetActive(false); panel.SetActive(false);
            root.AddComponent<CampaignMissionBridge>().Configure(Object.FindAnyObjectByType<MissionManager>(), hud,
                Object.FindAnyObjectByType<ToolInventory>(), tracker, label, claim);
            root.SetActive(true);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        }
    }
}
