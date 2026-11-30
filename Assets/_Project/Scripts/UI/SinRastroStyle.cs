using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    public static class SinRastroStyle
    {
        public static readonly Color Green=new Color32(0x13,0x2E,0x26,255);
        public static readonly Color Cream=new Color32(0xF6,0xEF,0xDF,255);
        public static readonly Color Yellow=new Color32(0xFF,0xCE,0x67,255);
        public static readonly Color TextInk=new Color32(0x15,0x2A,0x23,255);
        public static readonly Color Light=new Color32(0xFF,0xF7,0xE5,255);
        public static readonly Color Card=new Color32(0xFF,0xFC,0xF4,255);
        public static readonly Color Selected=new Color32(0xDC,0xE5,0xD7,255);
        public static readonly Color Border=new Color32(217,207,183,255);
        public static readonly Color Terracotta=new Color32(170,77,50,255);
        public static GameObject Surface(string name,Transform parent,Vector2 position,Vector2 size,Color fill,float radius=12f)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(SinRastroSurface)); root.transform.SetParent(parent,false); AppUi.Place(root,position,size);
            var graphic=root.GetComponent<SinRastroSurface>(); graphic.color=fill; graphic.Radius=radius; graphic.raycastTarget=true; return root;
        }
        public static TMP_Text Heading(string name,Transform parent,string value,Vector2 position,Vector2 size,float font=32f,bool light=false)
        {
            TMP_Text label=Text(name,parent,value,position,size,font,TextAlignmentOptions.Left,light); label.fontStyle=FontStyles.Bold; return label;
        }
        public static void Icon(Transform parent,int kind,Vector2 position)
        {
            GameObject chip=Surface("Fondo de icono",parent,position,new Vector2(64f,64f),new Color32(231,224,203,255),10f); chip.GetComponent<SinRastroSurface>().Thickness=0f;
            var root=new GameObject("Icono vectorial",typeof(RectTransform),typeof(SinRastroIcon)); root.transform.SetParent(chip.transform,false); AppUi.Place(root,Vector2.zero,Vector2.one*(kind<5?46f:40f));
            var icon=root.GetComponent<SinRastroIcon>(); icon.Kind=kind; icon.color=TextInk; icon.raycastTarget=false;
        }
        public static TMP_Text Text(string name,Transform parent,string value,Vector2 position,Vector2 size,float font=26f,TextAlignmentOptions alignment=TextAlignmentOptions.TopLeft,bool light=false)
        {
            TMP_Text label=AppUi.Text(name,parent,value,position,size,font,alignment);
            label.color=light?Light:TextInk; label.enableAutoSizing=false; label.overflowMode=TextOverflowModes.Overflow;
            return label;
        }
        public static Button Button(string name,Transform parent,string caption,Vector2 position,Vector2 size,bool primary=false)
        {
            GameObject root=Surface(name,parent,position,size,primary?Yellow:Card,10f); Button button=root.AddComponent<Button>(); button.targetGraphic=root.GetComponent<Image>();
            root.GetComponent<SinRastroSurface>().Stroke=primary?Green:Border;
            Text(name+" texto",root.transform,caption,Vector2.zero,size-new Vector2(18f,10f),27f,TextAlignmentOptions.Center).fontStyle=FontStyles.Bold;
            ColorBlock colors=button.colors;
            colors.normalColor=Color.white; colors.highlightedColor=new Color(.94f,.94f,.9f,1f);
            colors.pressedColor=new Color(.85f,.87f,.82f,1f); colors.selectedColor=Color.white;
            colors.disabledColor=new Color(.82f,.83f,.8f,1f); button.colors=colors;
            TMP_Text label=button.GetComponentInChildren<TMP_Text>(); label.color=TextInk;
            return button;
        }
        public static void Select(Button button,bool selected,bool navigation=false)
        {
            button.GetComponent<Image>().color=navigation?Cream:selected?Selected:Card;
            if(button.TryGetComponent<SinRastroSurface>(out var surface)) surface.Stroke=navigation?Cream:selected?Green:Border;
            foreach(TMP_Text label in button.GetComponentsInChildren<TMP_Text>()) label.color=TextInk;
            Transform chip=button.transform.Find("Fondo de icono");
            if(chip!=null) { chip.GetComponent<Image>().color=selected?Green:new Color32(231,224,203,255); chip.GetComponentInChildren<SinRastroIcon>().color=selected?Light:TextInk; }
        }
        public static void DarkText(Transform root)
        {
            foreach(TMP_Text label in root.GetComponentsInChildren<TMP_Text>(true)) label.color=TextInk;
        }
    }
}
