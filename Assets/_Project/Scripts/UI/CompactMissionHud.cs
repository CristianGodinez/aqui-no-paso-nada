using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Tools;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

namespace AquiNoPasoNada.UI
{
    public sealed class CompactMissionHud:MonoBehaviour
    {
        public static CompactMissionHud Current { get; private set; }
        private MissionManager mission;
        private ToolInventory tools;
        private MissionHudView view;
        private CleaningHud cleaning;
        private RectTransform fill;
        private SinRastroIcon icon;
        private TMP_Text selector,details;
        private float selectorUntil,tutorialUntil,nextDetails;
        private string lastTutorial;
        public bool GameplayVisible=>mission!=null && !mission.Activity.IsPaused && !mission.Activity.GameplayBlocked;
        public void Initialize(MissionManager manager,MissionHudView bindings,CleaningHud basic)
        {
            if(mission!=null) return;
            Current=this; mission=manager; view=bindings; cleaning=basic; tools=mission.Activity.GetComponent<ToolInventory>();
            CompactHudLayout.Build(transform,view,cleaning,out fill,out icon,out selector,out details); cleaning.EnableCompact();
            tools.SelectionChanged+=Select; tools.PresentationChanged+=Select; Select(tools.Selected); selectorUntil=0f;
        }
        public void Progress(MissionProgress value)
        {
            view.OverallProgress.text=value.DisplayPercent+" %"; fill.sizeDelta=new Vector2(424f*(float)value.Fraction,5f);
        }
        public void Message()
        {
            view.NotificationText.ForceMeshUpdate(true); float height=Mathf.Clamp(view.NotificationText.preferredHeight+26f,74f,220f);
            ((RectTransform)view.NotificationPanel.transform).sizeDelta=new Vector2(900f,height); view.NotificationText.rectTransform.sizeDelta=new Vector2(852f,height-26f);
        }
        public static string Tutorial(string text)
        {
            if(string.IsNullOrEmpty(text)) return string.Empty; string lower=text.ToLowerInvariant();
            if(lower.Contains("bolsa")) return "1 · Bolsa de basura. Apunta a un residuo y pulsa E.";
            if(lower.Contains("esponja")) return "2 · Esponja. Mantén clic y recorre la suciedad.";
            if(lower.Contains("trapeador")) return "3 · Trapeador. Limpia la suciedad del piso con clic.";
            if(lower.Contains("mueble")||lower.Contains("silla")) return "E · Recoge el mueble y vuelve a pulsar E en su destino.";
            if(lower.Contains("tab")) return "Tab · Consulta objetivos, pistas y controles.";
            if(lower.Contains("clic")) return "Mantén clic y recorre la suciedad con la herramienta correcta.";
            return text.Length<=100?text:text.Substring(0,97)+"…";
        }
        public void AttachBonusPanel(RectTransform panel)
        {
            panel.SetParent(view.ObjectivesPanel.transform,false); CompactHudLayout.Place(panel,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(0f,-77f),new Vector2(850f,210f));
            panel.GetComponent<UnityEngine.UI.Image>().color=new Color(.85f,.89f,.82f,.85f);
            TMP_Text text=panel.GetComponentInChildren<TMP_Text>(); CompactHudLayout.Style(text,22f,SinRastroStyle.TextInk);
            CompactHudLayout.Place(text.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(816f,180f));
        }
        private void Select(ToolDefinition tool)
        {
            if(tool==null || icon==null) return;
            icon.Kind=tool.Kind==ToolKind.TrashBag?2:tool.Kind==ToolKind.Sponge?0:1; selectorUntil=Time.time+1.6f;
        }
        private void LateUpdate()
        {
            if(mission==null) return;
            bool objectives=view.ObjectivesPanel.activeSelf,results=view.ResultsPanel.activeSelf||view.HomePanel.activeSelf;
            selector.transform.parent.gameObject.SetActive(!objectives&&!results&&Time.time<selectorUntil);
            if(lastTutorial!=view.TutorialText.text) { lastTutorial=view.TutorialText.text; tutorialUntil=Time.time+7f; }
            view.TutorialPanel.SetActive(!objectives&&!results&&!view.NotificationPanel.activeSelf&&!MissionFeedback.IsVisible&&string.IsNullOrEmpty(cleaning.PromptText.text)&&Time.time<tutorialUntil&&!string.IsNullOrEmpty(lastTutorial));
            if(objectives && Time.unscaledTime>=nextDetails)
            {
                nextDetails=Time.unscaledTime+.2f; ObjectiveHighlighter highlighter=mission.GetComponent<ObjectiveHighlighter>();
                if(highlighter==null) { details.text=string.Empty; return; }
                var few=new List<string>(); string[] names={"residuo","mancha","mueble","extra"};
                for(int index=0;index<4;index++)
                {
                    int count=highlighter.Remaining((HighlightKind)index); if(count>0 && count<=highlighter.Settings.FewRemainingThreshold) few.Add(count==1?"Falta 1 "+names[index]:"Faltan "+count+" "+names[index]+"s");
                }
                details.text=$"R · {highlighter.Duration:0.#} s de resaltado · {highlighter.ReuseSeconds:0.#} s de recarga · {highlighter.Distance:0} m\nBasura amarillo · manchas cian · muebles naranja · extras magenta"+(few.Count>0?"\n"+string.Join(" · ",few):string.Empty);
            }
        }
        private void OnDestroy()
        {
            if(tools!=null) { tools.SelectionChanged-=Select; tools.PresentationChanged-=Select; } if(Current==this) Current=null;
        }
    }
}
