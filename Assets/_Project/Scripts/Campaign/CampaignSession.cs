using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Campaign
{
    [DefaultExecutionOrder(-500)]
    public sealed class CampaignSession : MonoBehaviour
    {
        [SerializeField] private CampaignCatalog catalog;
        public static CampaignSession Current { get; private set; }
        public static string SavePathOverride { get; set; }
        public CampaignCatalog Catalog => catalog;
        public CampaignProgress Progress { get; private set; }
        public string ActiveContractId { get; private set; }
        public bool IsLoading { get; private set; }
        public bool HasEnteredApp { get; private set; }
        public string SaveFilePath { get; private set; }
        public Saving.GameOptionsService Options { get; private set; }
        private Saving.CheckpointRepository checkpoints;
        private string checkpointProfile;
        public Saving.MissionCheckpointRuntime ActiveMission { get; private set; }
        public string LastError { get; private set; }=string.Empty;
        public Saving.CheckpointRepository Checkpoints
        {
            get
            {
                if(checkpoints==null || checkpointProfile!=Progress.ProfileId) { checkpointProfile=Progress.ProfileId; checkpoints=new Saving.CheckpointRepository(SaveFilePath,checkpointProfile); }
                return checkpoints;
            }
        }
        public void AttachMission(Saving.MissionCheckpointRuntime runtime) { ActiveMission=runtime; }
        public void DetachMission(Saving.MissionCheckpointRuntime runtime) { if(ActiveMission==runtime) ActiveMission=null; }
        public bool SaveCurrentMission()
        {
            LastError=string.Empty;
            if(ActiveMission==null) return true;
            bool saved=ActiveMission.TrySave(out string error); LastError=error; return saved;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { Current = null; SavePathOverride = null; }
        public void Configure(CampaignCatalog data) { catalog = data; }
        private void Awake()
        {
            if (Current != null && Current != this) { Destroy(gameObject); return; }
            if (catalog == null) { Debug.LogError("SinRastro requiere su catálogo.", this); enabled = false; return; }
            Current = this; DontDestroyOnLoad(gameObject);
            string path = SavePathOverride ?? Path.Combine(Application.persistentDataPath, "sinrastro-save.json");
            SaveFilePath = path;
            Progress = new CampaignProgress(catalog, new Saving.JsonCampaignStore(path));
            Options=new Saving.GameOptionsService(path);
            gameObject.AddComponent<Player.BackgroundMusic>();
            SceneManager.sceneLoaded += SceneLoaded;
        }
        public bool StartContract(string id,bool restart=false)
        {
            if (IsLoading || !Progress.CanPlay(id)) return false;
            if(!(restart && ActiveContractId==id) && !SaveCurrentMission()) return false;
            if(restart && !Checkpoints.TryReset(id,out string error)) { LastError=error; return false; }
            if(ActiveMission!=null && restart) ActiveMission.AbandonForConfirmedRestart();
            string previous=ActiveContractId; ActiveContractId=id;
            if(Load(catalog.Contract(id).ScenePath)) return true;
            ActiveContractId=previous; LastError="No se pudo cargar el contrato. El guardado se conserva."; return false;
        }
        public bool ReturnHome()
        {
            if (IsLoading) return false;
            if(!SaveCurrentMission()) return false;
            string previous=ActiveContractId; ActiveContractId=null;
            if(Load(catalog.HomeScene)) return true;
            ActiveContractId=previous; LastError="No se pudo volver a SinRastro. El guardado se conserva."; return false;
        }
        public void ClearActiveContract() { ActiveContractId = null; }
        public void EnterApp() { HasEnteredApp = true; }
        private bool Load(string path)
        {
            IsLoading = true;
            try
            {
#if UNITY_EDITOR
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
#else
                SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
#endif
                return true;
            }
            catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
            {
                IsLoading = false; return false;
            }
        }
        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            IsLoading=false;
            foreach(GameObject root in scene.GetRootGameObjects())
            {
                var player=root.GetComponentInChildren<Player.FirstPersonController>(); if(player!=null) { Options.Apply(player); return; }
            }
            Options.Apply();
        }
        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= SceneLoaded;
            if (Current == this) Current = null;
        }
    }
}
