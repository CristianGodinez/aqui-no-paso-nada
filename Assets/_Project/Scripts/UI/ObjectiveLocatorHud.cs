using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Missions;
using TMPro;
using UnityEngine;

namespace AquiNoPasoNada.UI
{
    public sealed class ObjectiveLocatorHud:MonoBehaviour
    {
        private ObjectiveHighlighter owner;
        private Camera cameraView;
        private RectTransform area;
        private readonly List<TMP_Text> markers=new List<TMP_Text>();
        private readonly int[] remaining=new int[4];
        private float nextUpdate;
        public int VisibleMarkers { get; private set; }
        public static void Create(Transform canvas,ObjectiveHighlighter highlighter,Camera camera)
        {
            var root=new GameObject("Dirección de últimos objetivos",typeof(RectTransform),typeof(ObjectiveLocatorHud)); root.transform.SetParent(canvas,false);
            var hud=root.GetComponent<ObjectiveLocatorHud>(); hud.owner=highlighter; hud.cameraView=camera; hud.area=(RectTransform)root.transform;
            hud.area.anchorMin=Vector2.zero; hud.area.anchorMax=Vector2.one; hud.area.offsetMin=hud.area.offsetMax=Vector2.zero;
        }
        private void LateUpdate()
        {
            if(Time.unscaledTime<nextUpdate) return; nextUpdate=Time.unscaledTime+.05f; VisibleMarkers=0;
            if(owner!=null&&owner.IsHighlighting&&Time.timeScale>0f)
            {
                for(int index=0;index<remaining.Length;index++) remaining[index]=owner.Remaining((HighlightKind)index);
                foreach(var target in owner.Targets.Where(value=>value.IsPending))
                {
                    HighlightKind kind=target.Objective.HighlightKind;
                    if(remaining[(int)kind]>owner.Settings.FewRemainingThreshold) continue;
                    Vector3 point=target.Objective is TrashPickup trash?trash.InteractionPosition:target.Objective.HighlightRoot.position;
                    float distance=Vector3.Distance(cameraView.transform.position,point); if(distance>owner.Distance) continue;
                    if(VisibleMarkers>=markers.Count) markers.Add(CreateMarker());
                    TMP_Text label=markers[VisibleMarkers++]; label.gameObject.SetActive(true);
                    Vector3 viewport=cameraView.WorldToViewportPoint(point);
                    Vector2 direction=new Vector2(viewport.x-.5f,viewport.y-.5f); if(viewport.z<0f) direction=-direction;
                    bool offscreen=viewport.z<0f||Mathf.Abs(direction.x)>.4f||Mathf.Abs(direction.y)>.35f;
                    if(offscreen) direction/=Mathf.Max(Mathf.Abs(direction.x)/.4f,Mathf.Abs(direction.y)/.35f,.001f);
                    string arrow=!offscreen?"+":Mathf.Abs(direction.x)>Mathf.Abs(direction.y)?direction.x>0f?">":"<":direction.y>0f?"^":"v";
                    string name=kind==HighlightKind.Trash?"Residuo":kind==HighlightKind.Stain?"Mancha":kind==HighlightKind.Furniture?"Mueble":"Extra";
                    label.text=$"{arrow} {name} · {distance:0} m"; label.color=owner.Settings.ColorFor(kind);
                    label.rectTransform.anchoredPosition=new Vector2(direction.x*area.rect.width,direction.y*area.rect.height+26f);
                }
            }
            for(int i=VisibleMarkers;i<markers.Count;i++) markers[i].gameObject.SetActive(false);
        }
        private TMP_Text CreateMarker()
        {
            TMP_Text text=AppUi.Text("Pista de objetivo pendiente",transform,string.Empty,Vector2.zero,new Vector2(240f,42f),24f,TextAlignmentOptions.Center);
            text.fontStyle=FontStyles.Bold; text.outlineWidth=.22f; text.outlineColor=new Color32(12,24,20,255); text.raycastTarget=false; return text;
        }
    }
}
