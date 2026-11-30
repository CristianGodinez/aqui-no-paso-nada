using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static AquiNoPasoNada.UI.SinRastroStyle;

namespace AquiNoPasoNada.UI
{
    public static partial class SinRastroShell
    {
        public static SinRastroView Build(GameObject root,bool overlay)
        {
            Canvas canvas=root.GetComponent<Canvas>(); if(canvas==null) canvas=root.AddComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=overlay?500:100;
            CanvasScaler scaler=root.GetComponent<CanvasScaler>(); if(scaler==null) scaler=root.AddComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920f,1080f); scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            if(!root.TryGetComponent<GraphicRaycaster>(out _)) root.AddComponent<GraphicRaycaster>();
            var view=new SinRastroView(); view.Fade=root.GetComponent<CanvasGroup>(); if(view.Fade==null) view.Fade=root.AddComponent<CanvasGroup>();
            AppUi.Panel("Fondo SinRastro",root.transform,Vector2.zero,new Vector2(6000f,4000f),overlay?new Color(.015f,.03f,.02f,.65f):new Color(.025f,.04f,.03f),true);
            Transform body=Surface("Aplicación SinRastro compartida",root.transform,Vector2.zero,new Vector2(1760f,960f),Cream,20f).transform;
            body.gameObject.AddComponent<Mask>().showMaskGraphic=true;
            Transform header=AppUi.Panel("Encabezado SinRastro",body,new Vector2(0f,415f),new Vector2(1760f,130f),Green,true).transform;
            Heading("Marca",header,"<color=#FFF7E5>Sin</color><color=#FFCE67>Rastro</color>",new Vector2(-540f,0f),new Vector2(560f,82f),56f,true);
            Text("Saldo disponible",header,"Saldo disponible",new Vector2(580f,29f),new Vector2(480f,38f),27f,TextAlignmentOptions.Right,true);
            view.Balance=Text("Saldo SinRastro",header,string.Empty,new Vector2(580f,-18f),new Vector2(480f,60f),44f,TextAlignmentOptions.Right,true); view.Balance.color=Yellow; view.Balance.fontStyle=FontStyles.Bold;
            AppUi.Panel("Línea navegación",body,new Vector2(0f,272f),new Vector2(1760f,1.5f),Border);
            string[] names={"Contratos","Tiendita","Mensajes","Mi empresa"}; float[] xs={-710f,-485f,-255f,-10f};
            view.Tabs=new Button[4]; view.Pages=new GameObject[4]; view.TabUnderlines=new GameObject[4];
            for(int index=0;index<4;index++)
            {
                view.Tabs[index]=Button("Sección "+names[index],body,names[index],new Vector2(xs[index],310f),new Vector2(210f,66f)); Select(view.Tabs[index],false,true);
                view.TabUnderlines[index]=AppUi.Panel("Subrayado "+names[index],body,new Vector2(xs[index],273f),new Vector2(210f,5f),Terracotta);
                view.Pages[index]=AppUi.Panel("Página "+names[index],body,new Vector2(0f,-90f),new Vector2(1640f,700f),Cream,true);
            }
            view.MenuToggle=Button("Menú secundario de partida",body,"Partida",new Vector2(overlay?440f:710f,310f),new Vector2(220f,62f)); Select(view.MenuToggle,false,true);
            view.Resume=Button("Continuar misión",body,"Esc · Continuar",new Vector2(710f,310f),new Vector2(270f,62f)); Select(view.Resume,false,true); view.Resume.gameObject.SetActive(overlay);
            view.SecondaryPanel=Surface("Menú de partida",body,new Vector2(570f,overlay?-50f:30f),new Vector2(510f,overlay?610f:450f),Card,14f);
            Transform menu=view.SecondaryPanel.transform;
            Heading("Título menú de partida",menu,"Partida",new Vector2(0f,overlay?250f:170f),new Vector2(440f,50f),32f);
            view.Profile=Button("Opciones de partida",menu,"Administrar partida",new Vector2(0f,100f),new Vector2(440f,60f)); view.Profile.gameObject.SetActive(!overlay);
            view.Options=Button("Abrir opciones",menu,"Opciones",new Vector2(0f,overlay?180f:20f),new Vector2(440f,60f));
            view.Save=Button("Guardar partida",menu,"Guardar partida",new Vector2(0f,100f),new Vector2(440f,60f)); view.Save.gameObject.SetActive(overlay);
            view.Restart=Button("Reiniciar contrato pausa",menu,"Reiniciar contrato",new Vector2(0f,20f),new Vector2(440f,60f)); view.Restart.gameObject.SetActive(overlay);
            view.SaveHome=Button("Guardar y volver a SinRastro",menu,"Guardar y volver",new Vector2(0f,-60f),new Vector2(440f,60f)); view.SaveHome.gameObject.SetActive(overlay);
            view.Help=Button("Ayuda y controles",menu,"Ayuda y controles",new Vector2(0f,overlay?-140f:-60f),new Vector2(440f,60f));
            view.SaveQuit=Button("Guardar y salir",menu,overlay?"Guardar y salir":"Salir del juego",new Vector2(0f,overlay?-220f:-140f),new Vector2(440f,60f));
            AppUi.Panel("Separador de estado",body,new Vector2(0f,-420f),new Vector2(1760f,1.5f),Border);
            view.Status=Text("Estado del guardado",body,string.Empty,new Vector2(0f,-450f),new Vector2(1640f,44f),23f,TextAlignmentOptions.Left);
            CreateContracts(view); CreateShop(view); view.Messages=ScrollableText(view.Pages[2],"Bandeja de mensajes","Mensajes"); view.Company=ScrollableText(view.Pages[3],"Datos de empresa","Mi empresa");
            view.SecondaryPanel.transform.SetAsLastSibling(); CreateOptions(view,body); CreateStart(view,body); CreateDialog(view,body); CreateHelp(view,body);
            view.SecondaryPanel.SetActive(false); view.Fade.alpha=0f; return view;
        }
        private static TMP_Text ScrollableText(GameObject page,string name,string title)
        {
            Heading("Encabezado "+name,page.transform,title,new Vector2(0f,295f),new Vector2(1640f,88f),62f);
            GameObject viewport=Surface("Lectura "+name,page.transform,new Vector2(0f,-45f),new Vector2(1640f,560f),Card);
            RectTransform content=AppUi.Scroll(viewport,540f); TMP_Text label=Text(name,viewport.transform,string.Empty,Vector2.zero,new Vector2(1550f,540f),27f);
            AppUi.Top(label.rectTransform,0f,-20f); ContentSizeFitter fit=label.gameObject.AddComponent<ContentSizeFitter>(); fit.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
            viewport.GetComponent<ScrollRect>().content=label.rectTransform; Object.Destroy(content.gameObject); return label;
        }
    }
}
