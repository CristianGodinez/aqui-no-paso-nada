using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Player
{
    [DisallowMultipleComponent]
    public sealed class BackgroundMusic:MonoBehaviour
    {
        public const float BackgroundVolume=.16f;
        private AudioSource source;
        private void Awake()
        {
            var root=new GameObject("Música de fondo"); root.transform.SetParent(transform,false);
            source=root.AddComponent<AudioSource>(); source.playOnAwake=false; source.loop=true;
            source.spatialBlend=0f; source.volume=BackgroundVolume; source.ignoreListenerPause=true;
            source.clip=Resources.Load<AudioClip>("Audio/FlowerbedFields");
            root.AddComponent<AudioVolumeChannel>().Configure(true);
            SceneManager.sceneLoaded+=Loaded;
        }
        private void Start()=>Refresh(SceneManager.GetActiveScene());
        private void Loaded(Scene scene,LoadSceneMode mode)=>Refresh(scene);
        private void Refresh(Scene scene)
        {
            if(scene.path==UI.TitleScreen.ScenePath) { source.Stop(); return; }
            if(source.clip!=null&&!source.isPlaying) source.Play();
        }
        private void OnDestroy()=>SceneManager.sceneLoaded-=Loaded;
    }
}
