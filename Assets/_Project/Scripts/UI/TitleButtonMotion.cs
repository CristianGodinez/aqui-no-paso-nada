using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    public sealed class TitleButtonMotion:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler,IPointerUpHandler,ISelectHandler,IDeselectHandler
    {
        private Button button;
        private TMP_Text label;
        private Image background;
        private RectTransform underline;
        private TitleScreen owner;
        private CanvasGroup group;
        private float hover,pressed,intro;
        private bool focused,primary;
        public void Configure(TitleScreen controller,Button control,TMP_Text caption,Image fill,RectTransform line,bool isPrimary)
        {
            owner=controller; button=control; label=caption; background=fill; underline=line; primary=isPrimary;
            group=gameObject.AddComponent<CanvasGroup>(); intro=0f;
        }
        public void SetIntro(float amount) { intro=Mathf.Clamp01(amount); }
        private void Update()
        {
            if(button==null) return;
            hover=Mathf.MoveTowards(hover,focused&&button.interactable?1f:0f,Time.unscaledDeltaTime*8f);
            pressed=Mathf.MoveTowards(pressed,0f,Time.unscaledDeltaTime*6f);
            transform.localScale=Vector3.one*(1f+hover*.018f-pressed*.025f);
            group.alpha=intro;
            label.color=!button.interactable?new Color(.58f,.62f,.57f):primary?SinRastroStyle.Green:Color.Lerp(SinRastroStyle.Light,SinRastroStyle.Yellow,hover);
            background.color=primary?Color.Lerp(SinRastroStyle.Yellow,new Color(1f,.88f,.58f),hover):new Color(1f,.85f,.54f,hover*.085f);
            if(underline!=null) underline.localScale=new Vector3(Mathf.Lerp(.07f,1f,hover),1f,1f);
        }
        public void OnPointerEnter(PointerEventData data) { focused=true; if(button.interactable) owner.PlayHover(); }
        public void OnPointerExit(PointerEventData data) { focused=false; }
        public void OnPointerDown(PointerEventData data) { if(button.interactable) pressed=1f; }
        public void OnPointerUp(PointerEventData data) { }
        public void OnSelect(BaseEventData data) { focused=true; }
        public void OnDeselect(BaseEventData data) { focused=false; }
    }
}
