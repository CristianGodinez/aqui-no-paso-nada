using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    internal static class CompactHudLayout
    {
        internal static readonly Color Paper=new Color32(255,247,229,255);
        internal static readonly Color Green=new Color(.075f,.18f,.15f,.92f);
        internal static readonly Color Accent=new Color32(107,185,143,255);
        internal static void Place(RectTransform rect,Vector2 anchor,Vector2 pivot,Vector2 point,Vector2 size)
        {
            rect.anchorMin=rect.anchorMax=anchor; rect.pivot=pivot; rect.anchoredPosition=point; rect.sizeDelta=size; rect.localScale=Vector3.one;
        }
        internal static RectTransform Panel(string name,Transform parent,Vector2 anchor,Vector2 pivot,Vector2 point,Vector2 size,Color color)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(SinRastroSurface)); root.transform.SetParent(parent,false);
            var rect=(RectTransform)root.transform; Place(rect,anchor,pivot,point,size);
            var image=root.GetComponent<SinRastroSurface>(); image.color=color; image.Thickness=0f; image.Radius=8f; image.raycastTarget=false; return rect;
        }
        internal static TMP_Text Text(string name,Transform parent,string value,Vector2 point,Vector2 size,float font,Color color)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)); root.transform.SetParent(parent,false);
            var text=root.GetComponent<TMP_Text>(); Place(text.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),point,size);
            text.font=TMP_Settings.defaultFontAsset; text.fontSize=font; text.color=color; text.text=value; text.textWrappingMode=TextWrappingModes.Normal; text.alignment=TextAlignmentOptions.Left; text.raycastTarget=false; return text;
        }
        internal static void Style(TMP_Text text,float size,Color color,TextAlignmentOptions alignment=TextAlignmentOptions.TopLeft)
        {
            text.fontSize=size; text.color=color; text.alignment=alignment; text.raycastTarget=false; text.textWrappingMode=TextWrappingModes.Normal; text.enableAutoSizing=false;
        }
        internal static void Build(Transform root,MissionHudView view,CleaningHud cleaning,out RectTransform overallFill,out SinRastroIcon icon,out TMP_Text selector,out TMP_Text detail)
        {
            Transform oldControls=root.Find("Controles"); if(oldControls!=null) oldControls.gameObject.SetActive(false);
            RectTransform header=(RectTransform)view.Title.transform.parent;
            Place(header,new Vector2(0f,1f),new Vector2(0f,1f),new Vector2(28f,-24f),new Vector2(460f,114f)); header.GetComponent<Image>().color=Green;
            Style(view.Title,27f,Paper); Place(view.Title.rectTransform,new Vector2(0f,1f),new Vector2(0f,1f),new Vector2(18f,-13f),new Vector2(344f,65f));
            view.OverallProgress.transform.parent.gameObject.SetActive(false); view.OverallProgress.transform.SetParent(header,false);
            Style(view.OverallProgress,29f,Accent,TextAlignmentOptions.Right); Place(view.OverallProgress.rectTransform,new Vector2(1f,1f),new Vector2(1f,1f),new Vector2(-18f,-15f),new Vector2(82f,42f));
            RectTransform track=Panel("Barra general compacta",header,new Vector2(0f,1f),new Vector2(0f,1f),new Vector2(18f,-84f),new Vector2(424f,5f),new Color(.3f,.39f,.33f,1f));
            overallFill=Panel("Avance general",track,Vector2.zero,Vector2.zero,Vector2.zero,new Vector2(424f,5f),Accent);
            Text("Ayuda de objetivos",header,"Tab · Objetivos",new Vector2(0f,-45f),new Vector2(424f,18f),16f,new Color(.78f,.85f,.77f)).alignment=TextAlignmentOptions.Right;
            view.FurnitureCount.gameObject.SetActive(false); cleaning.TrashText.gameObject.SetActive(false); cleaning.StainText.gameObject.SetActive(false);
            RectTransform badge=Panel("Herramienta compacta",root,Vector2.zero,Vector2.zero,new Vector2(28f,26f),new Vector2(340f,54f),Green);
            cleaning.ToolText.transform.SetParent(badge,false); Style(cleaning.ToolText,23f,Paper,TextAlignmentOptions.MidlineLeft);
            Place(cleaning.ToolText.rectTransform,new Vector2(0f,.5f),new Vector2(0f,.5f),new Vector2(62f,0f),new Vector2(265f,46f));
            var glyph=new GameObject("Icono de herramienta",typeof(RectTransform),typeof(SinRastroIcon)); glyph.transform.SetParent(badge,false); icon=glyph.GetComponent<SinRastroIcon>(); icon.color=Accent; icon.raycastTarget=false;
            Place(icon.rectTransform,new Vector2(0f,.5f),new Vector2(0f,.5f),new Vector2(14f,0f),new Vector2(34f,34f));
            RectTransform selection=Panel("Selector temporal de herramientas",root,Vector2.zero,Vector2.zero,new Vector2(28f,132f),new Vector2(570f,36f),Green);
            selector=Text("Teclas de herramientas",selection,"1 Bolsa   2 Esponja   3 Trapeador",Vector2.zero,new Vector2(542f,30f),21f,Paper); selection.gameObject.SetActive(false);
            Style(cleaning.PromptText,24f,Paper,TextAlignmentOptions.Center); Place(cleaning.PromptText.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(0f,-67f),new Vector2(660f,38f));
            RectTransform progress=(RectTransform)cleaning.ProgressPanel.transform; Place(progress,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(0f,-109f),new Vector2(250f,30f)); progress.GetComponent<Image>().color=new Color(.075f,.15f,.12f,.85f);
            Place(cleaning.ProgressFill.parent as RectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(-20f,0f),new Vector2(180f,5f));
            cleaning.ProgressFill.GetComponent<Image>().color=Accent; Style(cleaning.ProgressText,18f,Paper,TextAlignmentOptions.Center);
            Place(cleaning.ProgressText.rectTransform,new Vector2(1f,.5f),new Vector2(1f,.5f),new Vector2(-5f,0f),new Vector2(48f,25f));
            Place((RectTransform)view.NotificationPanel.transform,new Vector2(.5f,0f),new Vector2(.5f,0f),new Vector2(0f,140f),new Vector2(900f,154f)); view.NotificationPanel.GetComponent<Image>().color=Green;
            Style(view.NotificationText,26f,Paper,TextAlignmentOptions.Center); Place(view.NotificationText.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(852f,130f));
            Place((RectTransform)view.TutorialPanel.transform,new Vector2(.5f,0f),new Vector2(.5f,0f),new Vector2(0f,28f),new Vector2(690f,62f)); view.TutorialPanel.GetComponent<Image>().color=Green;
            Style(view.TutorialText,20f,Paper,TextAlignmentOptions.Center); Place(view.TutorialText.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(660f,54f));
            view.DestinationText.gameObject.SetActive(false);
            Place((RectTransform)view.ObjectivesPanel.transform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),Vector2.zero,new Vector2(920f,790f)); view.ObjectivesPanel.GetComponent<Image>().color=SinRastroStyle.Cream;
            Style(view.ObjectivesText,25f,SinRastroStyle.TextInk); Place(view.ObjectivesText.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(0f,206f),new Vector2(850f,300f));
            Text("Ayuda de partida",view.ObjectivesPanel.transform,"WASD Mover · Shift Correr · Espacio Saltar · Ctrl Agacharse\n1/2/3 Herramientas · E Recoger / colocar / soltar · Clic Limpiar\nEsc SinRastro y ayuda · Tab Cerrar objetivos",new Vector2(0f,-263f),new Vector2(850f,95f),21f,SinRastroStyle.TextInk);
            detail=Text("Detalles del resaltado",view.ObjectivesPanel.transform,string.Empty,new Vector2(0f,-351f),new Vector2(850f,64f),18f,SinRastroStyle.TextInk);
        }
    }
}
