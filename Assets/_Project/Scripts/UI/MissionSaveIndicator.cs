using AquiNoPasoNada.Saving;
using TMPro;
using UnityEngine;

namespace AquiNoPasoNada.UI
{
    public sealed class MissionSaveIndicator:MonoBehaviour
    {
        private MissionCheckpointRuntime checkpoint;
        private TMP_Text label;
        private float hideAt,nextNotice;
        public static void Create(Transform canvas,MissionCheckpointRuntime runtime)
        {
            TMP_Text text=AppUi.Text("Indicador de guardado",canvas,string.Empty,new Vector2(630f,-418f),new Vector2(560f,58f),22f,TextAlignmentOptions.Right);
            if(canvas.GetComponent<MissionHud>()?.IsCompact??false) { CompactHudLayout.Place(text.rectTransform,Vector2.one,Vector2.one,new Vector2(-28f,-252f),new Vector2(440f,32f)); text.fontSize=18f; }
            var indicator=text.gameObject.AddComponent<MissionSaveIndicator>(); indicator.label=text; indicator.checkpoint=runtime; runtime.Changed+=indicator.Refresh;
        }
        private void Refresh()
        {
            if(!string.IsNullOrEmpty(checkpoint.Error)) { label.text=checkpoint.Error;label.color=new Color(1f,.64f,.3f);return; }
            if(checkpoint.IsSaving||checkpoint.Status=="Guardando..."||Time.unscaledTime<nextNotice) return;
            label.text=checkpoint.Status; label.color=AppUi.Paper; hideAt=Time.unscaledTime+1.8f; nextNotice=Time.unscaledTime+15f;
        }
        private void Update() { if(checkpoint!=null && string.IsNullOrEmpty(checkpoint.Error) && Time.unscaledTime>hideAt) label.text=string.Empty; }
        private void OnDestroy() { if(checkpoint!=null) checkpoint.Changed-=Refresh; }
    }
}
