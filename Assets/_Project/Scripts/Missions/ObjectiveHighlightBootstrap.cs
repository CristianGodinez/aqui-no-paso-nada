using System.Linq;
using AquiNoPasoNada.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Missions
{
    public static class ObjectiveHighlightBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install() { SceneManager.sceneLoaded-=Attach; SceneManager.sceneLoaded+=Attach; }
        private static void Attach(Scene scene,LoadSceneMode mode)
        {
            var roots=scene.GetRootGameObjects();
            MissionManager mission=roots.SelectMany(root=>root.GetComponentsInChildren<MissionManager>()).SingleOrDefault();
            FirstPersonController player=roots.SelectMany(root=>root.GetComponentsInChildren<FirstPersonController>()).SingleOrDefault();
            if(mission==null || player==null || mission.TryGetComponent<ObjectiveHighlighter>(out _)) return;
            var settings=Resources.Load<ObjectiveHighlightSettings>("Objectives/ResaltadoObjetivos");
            if(settings==null) { Debug.LogError("No existe la configuración de resaltado de objetivos."); return; }
            mission.gameObject.AddComponent<ObjectiveHighlighter>().Configure(player.GetComponent<PrototypeInput>(),player.GetComponent<PlayerActivityState>(),player.GetComponentInChildren<Camera>(),mission,settings);
        }
    }
}
