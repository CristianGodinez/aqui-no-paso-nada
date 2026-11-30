using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    public sealed partial class TitleScreen
    {
        private TMP_Text topTitle,bottomTitle,tagline;
        private void Build()
        {
            var ui=new GameObject("Pantalla principal cinematográfica",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)); ui.transform.SetParent(transform,false);
            canvas=ui.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=200;
            var scaler=ui.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920f,1080f); scaler.matchWidthOrHeight=1f;
            var scrim=new GameObject("Degradado de lectura",typeof(RectTransform),typeof(TitleScrim)); scrim.transform.SetParent(ui.transform,false); Stretch((RectTransform)scrim.transform); scrim.GetComponent<TitleScrim>().raycastTarget=false;
            column=Rect("Identidad y acciones",ui.transform); column.anchorMin=column.anchorMax=column.pivot=new Vector2(0f,1f);
            controls=column.gameObject.AddComponent<CanvasGroup>();
            var identity=Rect("Logotipo del juego",column); logo=identity.gameObject.AddComponent<CanvasGroup>(); Stretch(identity);
            TextAt("Línea de identidad",identity,"SIMULADOR DE DESASTRES FESTIVOS",new Vector2(0f,78f),new Vector2(740f,36f),23f,SinRastroStyle.Yellow).characterSpacing=3f;
            topTitle=TextAt("AQUÍ NO",identity,"AQUÍ NO",new Vector2(-4f,140f),new Vector2(750f,125f),104f,SinRastroStyle.Light); topTitle.fontStyle=FontStyles.Bold;
            bottomTitle=TextAt("PASÓ NADA",identity,"PASÓ NADA",new Vector2(-6f,238f),new Vector2(790f,145f),118f,SinRastroStyle.Yellow); bottomTitle.fontStyle=FontStyles.Bold|FontStyles.Italic;
            var stroke=PanelAt("Pasada de limpieza",identity,new Vector2(5f,359f),new Vector2(590f,7f),SinRastroStyle.Yellow,false); stroke.transform.localRotation=Quaternion.Euler(0f,0f,1.2f);
            var sparkle=Rect("Destello de limpieza",identity); PlaceTop(sparkle,new Vector2(682f,172f),new Vector2(52f,65f)); var spark=sparkle.gameObject.AddComponent<TitleSpark>(); spark.color=SinRastroStyle.Light; spark.raycastTarget=false;
            tagline=TextAt("Lema del juego",identity,"Tú no viste nada. Tú solo limpias.",new Vector2(0f,389f),new Vector2(750f,70f),29f,SinRastroStyle.Light);
            PlayButton=Action("Jugar","JUGAR",478f,82f,true); PlayButton.onClick.AddListener(Play);
            ContinueButton=Action("Continuar","CONTINUAR",581f,85f,false); ContinueButton.onClick.AddListener(Continue);
            continueCaption=TextAt("Estado de Continuar",ContinueButton.transform,string.Empty,new Vector2(22f,49f),new Vector2(620f,32f),23f,new Color(.78f,.79f,.70f));
            OptionsButton=Action("Opciones","OPCIONES",689f,62f,false); OptionsButton.onClick.AddListener(OpenOptions);
            ExitButton=Action("Salir","SALIR",765f,62f,false); ExitButton.onClick.AddListener(Exit);
            TextAt("Pie de presentación",identity,"SAN LUIS POTOSÍ  /  DESPUÉS DE LA CARNITA",new Vector2(0f,990f),new Vector2(850f,42f),21f,new Color(.8f,.82f,.74f)).characterSpacing=1.5f;
            status=TextAt("Estado del título",ui.transform,string.Empty,Vector2.zero,new Vector2(1400f,60f),25f,SinRastroStyle.Yellow);
            status.rectTransform.anchorMin=status.rectTransform.anchorMax=status.rectTransform.pivot=new Vector2(.5f,0f); status.rectTransform.anchoredPosition=new Vector2(0f,34f); status.alignment=TextAlignmentOptions.Center;
            BuildDialogs(ui.transform);
            var curtain=new GameObject("Transición de entrada",typeof(RectTransform),typeof(Image),typeof(CanvasGroup)); curtain.transform.SetParent(ui.transform,false); Stretch((RectTransform)curtain.transform);
            curtain.GetComponent<Image>().color=new Color(.018f,.033f,.028f); fade=curtain.GetComponent<CanvasGroup>(); fade.alpha=0f; fade.blocksRaycasts=false;
            Layout();
        }
        private Button Action(string name,string label,float y,float height,bool primary)
        {
            GameObject root=PanelAt(name,column,new Vector2(0f,y),new Vector2(primary?540f:700f,height),primary?SinRastroStyle.Yellow:Color.clear,true);
            var button=root.AddComponent<Button>(); button.transition=Selectable.Transition.None; button.targetGraphic=root.GetComponent<Image>();
            TMP_Text text=TextAt(name+" texto",root.transform,label,new Vector2(22f,primary?12f:8f),new Vector2(580f,56f),primary?43f:32f,primary?SinRastroStyle.Green:SinRastroStyle.Light); text.fontStyle=FontStyles.Bold;
            if(primary) TextAt("Flecha jugar",root.transform,"→",new Vector2(458f,8f),new Vector2(60f,60f),47f,SinRastroStyle.Green);
            RectTransform line=(RectTransform)PanelAt("Subrayado de "+name,root.transform,new Vector2(22f,height-4f),new Vector2(primary?496f:590f,3f),SinRastroStyle.Yellow,false).transform;
            var motion=root.AddComponent<TitleButtonMotion>(); motion.Configure(this,button,text,root.GetComponent<Image>(),line,primary); motions.Add(motion);
            return button;
        }
        private void BuildDialogs(Transform parent)
        {
            optionsRoot=PanelAt("Opciones del título",parent,Vector2.zero,Vector2.zero,new Color(.015f,.025f,.02f,.86f),true); Stretch((RectTransform)optionsRoot.transform);
            dialogBody=Rect("Opciones compartidas de SinRastro",optionsRoot.transform); AppUi.Place(dialogBody.gameObject,new Vector2(0f,80f),new Vector2(1760f,960f));
            OptionsView=new SinRastroView(); SinRastroShell.CreateOptions(OptionsView,dialogBody); OptionsView.OptionsPanel.SetActive(true);
            OptionsView.ApplyOptions.onClick.AddListener(SaveOptions); OptionsView.BackOptions.onClick.AddListener(CloseDialog); optionsRoot.SetActive(false);
        }
        private void Layout()
        {
            if(column==null) return;
            float width=((RectTransform)canvas.transform).rect.width;
            float x=Mathf.Clamp(width*.054f,48f,104f),scale=Mathf.Clamp((width-x*2f)/790f,.58f,1f);
            column.anchoredPosition=new Vector2(x,0f); column.sizeDelta=new Vector2(800f,1080f); column.localScale=new Vector3(scale,1f,1f);
            if(dialogBody!=null) dialogBody.localScale=Vector3.one*Mathf.Min(1f,(width-70f)/1640f);
        }
        private static RectTransform Rect(string name,Transform parent)
        {
            var obj=new GameObject(name,typeof(RectTransform)); obj.transform.SetParent(parent,false); return (RectTransform)obj.transform;
        }
        private static void Stretch(RectTransform rect) { rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero; }
        private static GameObject PanelAt(string name,Transform parent,Vector2 position,Vector2 size,Color color,bool blocks)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(Image)); root.transform.SetParent(parent,false); PlaceTop((RectTransform)root.transform,position,size); root.GetComponent<Image>().color=color; root.GetComponent<Image>().raycastTarget=blocks; return root;
        }
        private static TMP_Text TextAt(string name,Transform parent,string value,Vector2 position,Vector2 size,float font,Color color)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)); root.transform.SetParent(parent,false); PlaceTop((RectTransform)root.transform,position,size);
            var text=root.GetComponent<TMP_Text>(); text.font=TMP_Settings.defaultFontAsset; text.text=value; text.fontSize=font; text.color=color; text.raycastTarget=false; text.textWrappingMode=TextWrappingModes.NoWrap; text.overflowMode=TextOverflowModes.Overflow; return text;
        }
        private static void PlaceTop(RectTransform rect,Vector2 position,Vector2 size) { rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(0f,1f); rect.anchoredPosition=new Vector2(position.x,-position.y); rect.sizeDelta=size; }
    }
}
