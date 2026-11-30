using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    public static class AppUi
    {
        public static readonly Color Ink=new Color(.035f,.105f,.11f,1f);
        public static readonly Color Card=new Color(.085f,.22f,.22f,1f);
        public static readonly Color Paper=new Color(.94f,.91f,.8f,1f);
        public static readonly Color Accent=new Color(.08f,.47f,.36f,1f);
        public static RectTransform Place(GameObject root,Vector2 position,Vector2 size)
        {
            RectTransform rect=root.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.one*.5f;
            rect.anchoredPosition=position; rect.sizeDelta=size; return rect;
        }
        public static GameObject Panel(string name,Transform parent,Vector2 position,Vector2 size,Color color,bool blocks=false)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(Image)); root.transform.SetParent(parent,false); Place(root,position,size);
            Image image=root.GetComponent<Image>(); image.color=color; image.raycastTarget=blocks; return root;
        }
        public static TMP_Text Text(string name,Transform parent,string value,Vector2 position,Vector2 size,float fontSize=26f,TextAlignmentOptions alignment=TextAlignmentOptions.TopLeft)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)); root.transform.SetParent(parent,false); Place(root,position,size);
            TMP_Text text=root.GetComponent<TMP_Text>(); text.font=TMP_Settings.defaultFontAsset; text.text=value; text.fontSize=fontSize; text.alignment=alignment;
            text.color=Paper; text.raycastTarget=false; text.textWrappingMode=TextWrappingModes.Normal; return text;
        }
        public static Button Button(string name,Transform parent,string caption,Vector2 position,Vector2 size)
        {
            GameObject root=Panel(name,parent,position,size,Accent,true); Button button=root.AddComponent<Button>(); button.targetGraphic=root.GetComponent<Image>();
            ColorBlock colors=button.colors; colors.highlightedColor=new Color(.65f,1f,.85f); colors.pressedColor=new Color(.5f,.8f,.7f); colors.disabledColor=new Color(.5f,.56f,.54f,.5f); colors.fadeDuration=.08f; button.colors=colors;
            Navigation navigation=button.navigation; navigation.mode=Navigation.Mode.None; button.navigation=navigation;
            Text(name+" texto",root.transform,caption,Vector2.zero,size-new Vector2(16f,8f),25f,TextAlignmentOptions.Center); return button;
        }
        public static void Caption(Button button,string caption)=>button.GetComponentInChildren<TMP_Text>().text=caption;
        public static RectTransform Scroll(GameObject viewport,float height)
        {
            viewport.GetComponent<Image>().raycastTarget=true; viewport.AddComponent<RectMask2D>();
            var content=new GameObject("Contenido desplazable",typeof(RectTransform)); content.transform.SetParent(viewport.transform,false);
            RectTransform rect=content.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,1f); rect.anchoredPosition=Vector2.zero; rect.sizeDelta=new Vector2(1240f,height);
            ScrollRect scroll=viewport.AddComponent<ScrollRect>(); scroll.viewport=(RectTransform)viewport.transform; scroll.content=rect; scroll.horizontal=false; scroll.vertical=true;
            scroll.scrollSensitivity=50f; scroll.movementType=ScrollRect.MovementType.Clamped; scroll.verticalNormalizedPosition=1f; return rect;
        }
        public static void Top(RectTransform rect,float x,float y)
        {
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,1f); rect.anchoredPosition=new Vector2(x,y);
        }
        public static Slider Slider(string name,Transform parent,string caption,float y,float minimum,float maximum)
        {
            Text(name+" etiqueta",parent,caption,new Vector2(-50f,y+46f),new Vector2(1000f,42f));
            GameObject root=Panel(name,parent,new Vector2(-50f,y),new Vector2(1000f,30f),Ink,true);
            GameObject fill=Panel("Relleno",root.transform,Vector2.zero,new Vector2(1000f,30f),Accent);
            RectTransform fillRectangle=(RectTransform)fill.transform; fillRectangle.anchorMin=Vector2.zero; fillRectangle.anchorMax=Vector2.one; fillRectangle.offsetMin=fillRectangle.offsetMax=Vector2.zero;
            GameObject handle=Panel("Control",root.transform,Vector2.zero,new Vector2(22f,48f),Paper,true);
            Slider slider=root.AddComponent<Slider>(); slider.fillRect=(RectTransform)fill.transform; slider.handleRect=(RectTransform)handle.transform; slider.targetGraphic=handle.GetComponent<Image>();
            slider.minValue=minimum; slider.maxValue=maximum;
            TMP_Text value=Text(name+" valor",parent,string.Empty,new Vector2(520f,y),new Vector2(100f,42f),24f,TextAlignmentOptions.Center);
            slider.onValueChanged.AddListener(number=>value.text=number.ToString("0.00")); return slider;
        }
        public static Toggle Toggle(string name,Transform parent,string caption,Vector2 position)
        {
            GameObject root=Panel(name,parent,position,new Vector2(1050f,55f),Card,true); Toggle toggle=root.AddComponent<Toggle>();
            GameObject square=Panel("Casilla",root.transform,new Vector2(-480f,0f),new Vector2(36f,36f),Ink);
            GameObject check=Panel("Marca",square.transform,Vector2.zero,new Vector2(24f,24f),Accent); toggle.graphic=check.GetComponent<Image>(); toggle.targetGraphic=square.GetComponent<Image>();
            Text(name+" etiqueta",root.transform,caption,new Vector2(25f,0f),new Vector2(940f,45f),25f,TextAlignmentOptions.Left); return toggle;
        }
    }
}
