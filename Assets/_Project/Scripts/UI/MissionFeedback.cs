using AquiNoPasoNada.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    public sealed class MissionFeedback:MonoBehaviour
    {
        private static MissionFeedback current;
        private TMP_Text label;
        private CanvasGroup group;
        private double until;
        private AudioSource sound;
        private AudioClip clip;
        public static bool IsVisible=>current!=null && current.group!=null && current.group.alpha>.05f;
        public static void Show(string message,bool purchase=false,bool showPanel=true)
        {
            if(current==null)
            {
                var root=new GameObject("Confirmaciones breves",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(CanvasGroup),typeof(MissionFeedback));
                Canvas canvas=root.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=900;
                CanvasScaler scaler=root.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920f,1080f);
                current=root.GetComponent<MissionFeedback>(); current.group=root.GetComponent<CanvasGroup>(); current.group.blocksRaycasts=false;
                GameObject panel=AppUi.Panel("Aviso breve",root.transform,new Vector2(160f,365f),new Vector2(1180f,65f),AppUi.Accent);
                current.label=AppUi.Text("Texto del aviso",panel.transform,message,Vector2.zero,new Vector2(1140f,55f),28f,TextAlignmentOptions.Center);
                current.sound=root.AddComponent<AudioSource>(); current.sound.playOnAwake=false; current.sound.ignoreListenerPause=true;
                AudioVolumeChannel channel=root.AddComponent<AudioVolumeChannel>();
                var options=Campaign.CampaignSession.Current?.Options.Current; if(options!=null) channel.Apply(options.effects,options.music);
                var tools=Resources.FindObjectsOfTypeAll<Tools.ToolDefinition>();
                foreach(var tool in tools) if(tool.CompletionSound!=null) { current.clip=tool.CompletionSound; break; }
            }
            bool compact=CompactMissionHud.Current!=null && CompactMissionHud.Current.GameplayVisible;
            RectTransform panelRect=(RectTransform)current.label.transform.parent;
            CompactHudLayout.Place(panelRect,compact?new Vector2(.5f,0f):new Vector2(.5f,.5f),new Vector2(.5f,.5f),compact?new Vector2(0f,112f):new Vector2(160f,365f),compact?new Vector2(650f,44f):new Vector2(1180f,65f));
            panelRect.GetComponent<Image>().color=compact?CompactHudLayout.Green:AppUi.Accent; current.label.color=compact?CompactHudLayout.Paper:Color.white; current.label.fontSize=compact?23f:28f; current.label.rectTransform.sizeDelta=compact?new Vector2(620f,38f):new Vector2(1140f,55f);
            current.label.text=message; current.until=Time.unscaledTimeAsDouble+2.4d; current.group.alpha=showPanel?1f:0f;
            if(purchase && current.clip!=null) current.sound.PlayOneShot(current.clip,.45f);
        }
        private void Update() { if(Time.unscaledTimeAsDouble>until) group.alpha=Mathf.MoveTowards(group.alpha,0f,Time.unscaledDeltaTime*4f); }
    }
}
