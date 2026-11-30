using System.Collections.Generic;
using AquiNoPasoNada.Missions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    public sealed class ObjectiveHighlightHud : MonoBehaviour
    {
        private ObjectiveHighlighter highlighter;
        private TMP_Text label;
        private bool compact;
        public string Text=>label!=null?label.text:string.Empty;
        public static ObjectiveHighlightHud Create(Transform parent,ObjectiveHighlighter owner)
        {
            var panel=new GameObject("Resaltado de objetivos",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(ObjectiveHighlightHud));
            panel.transform.SetParent(parent,false);
            var rectangle=(RectTransform)panel.transform; rectangle.anchorMin=rectangle.anchorMax=rectangle.pivot=Vector2.zero;
            rectangle.anchoredPosition=new Vector2(30f,205f); rectangle.sizeDelta=new Vector2(900f,70f);
            Image background=panel.GetComponent<Image>(); background.color=new Color(.025f,.05f,.045f,.82f); background.raycastTarget=false;
            var text=new GameObject("Estado del resaltado",typeof(RectTransform),typeof(TextMeshProUGUI)); text.transform.SetParent(panel.transform,false);
            var textRect=(RectTransform)text.transform; textRect.anchorMin=Vector2.zero; textRect.anchorMax=Vector2.one; textRect.offsetMin=new Vector2(14f,6f); textRect.offsetMax=new Vector2(-14f,-6f);
            var result=panel.GetComponent<ObjectiveHighlightHud>(); result.highlighter=owner; result.label=text.GetComponent<TMP_Text>();
            result.compact=parent.GetComponent<MissionHud>()?.IsCompact??false;
            if(result.compact) { rectangle.anchoredPosition=new Vector2(28f,92f); rectangle.sizeDelta=new Vector2(310f,30f); background.color=new Color(.075f,.18f,.15f,.78f); textRect.offsetMin=new Vector2(10f,1f); textRect.offsetMax=new Vector2(-8f,-1f); }
            TMP_Text reference=parent.GetComponentInChildren<TMP_Text>(); if(reference!=null) result.label.font=reference.font;
            result.label.fontSize=20f; result.label.alignment=TextAlignmentOptions.Left; result.label.raycastTarget=false;
            result.Refresh(false); return result;
        }
        public void Refresh(bool completed)
        {
            gameObject.SetActive(!completed); if(completed) return;
            if(compact)
            {
                label.text=highlighter.IsHighlighting?"[R] Resaltado activo":highlighter.CooldownRemaining>0f?$"[R] Disponible en {Mathf.CeilToInt(highlighter.CooldownRemaining)} s":"[R] Resaltar"; return;
            }
            string status=highlighter.IsHighlighting?"[R] RESALTADO · <color=#FFD115>Basura</color> · <color=#0FEBFF>Manchas</color> · <color=#FF600D>Muebles</color> · <color=#FF1FC7>Extras</color>":
                highlighter.CooldownRemaining>0f?$"[R] Reutilizable en {Mathf.CeilToInt(highlighter.CooldownRemaining)} s":"[R] Resaltado disponible · Localiza tareas pendientes";
            var remaining=new List<string>();
            Add(remaining,HighlightKind.Trash,"residuo","residuos"); Add(remaining,HighlightKind.Stain,"mancha","manchas");
            Add(remaining,HighlightKind.Furniture,"mueble","muebles"); Add(remaining,HighlightKind.Extra,"extra","extras");
            label.text=status+$" · {highlighter.Duration:0.#} s / {highlighter.ReuseSeconds:0.#} s / {highlighter.Distance:0} m"+
                (remaining.Count>0?"\n"+string.Join(" · ",remaining):"\nResalta solo tareas pendientes; la decoración conserva su aspecto.");
        }
        private void Add(List<string> lines,HighlightKind kind,string singular,string plural)
        {
            int count=highlighter.Remaining(kind);
            if(count>0 && count<=highlighter.Settings.FewRemainingThreshold) lines.Add(count==1?"Falta 1 "+singular:"Faltan "+count+" "+plural);
        }
    }
}
