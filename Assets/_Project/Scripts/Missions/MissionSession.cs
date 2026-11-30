using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Missions
{
    public sealed class MissionSession : MonoBehaviour
    {
        [SerializeField] private AquiNoPasoNada.Furniture.FurnitureCarryController carry;

        public void Configure(AquiNoPasoNada.Furniture.FurnitureCarryController controller)
        {
            carry = controller;
        }

        public void Restart()
        {
            var campaign=Campaign.CampaignSession.Current;
            if(campaign!=null && campaign.Catalog.Contract(campaign.ActiveContractId)?.ScenePath==gameObject.scene.path)
            {
                campaign.StartContract(campaign.ActiveContractId,true); return;
            }
            string scenePath = gameObject.scene.path;
            if (string.IsNullOrEmpty(scenePath))
            {
                Debug.LogError("La misión debe estar guardada para reiniciarse.", this);
                return;
            }
            if (carry != null)
                carry.Cancel();
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
#endif
        }
    }
}
