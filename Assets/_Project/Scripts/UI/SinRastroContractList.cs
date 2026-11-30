using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    internal static class SinRastroContractList
    {
        internal static void EnableMessageScroll(TMP_Text label)
        {
            GameObject page=label.transform.parent.gameObject;
            if(page.TryGetComponent<ScrollRect>(out _)) return;
            page.AddComponent<RectMask2D>(); page.GetComponent<Image>().raycastTarget=true;
            label.enableAutoSizing=false; label.alignment=TextAlignmentOptions.TopLeft;
            RectTransform rect=label.rectTransform;
            rect.anchorMin=new Vector2(.5f,1f); rect.anchorMax=rect.anchorMin; rect.pivot=new Vector2(.5f,1f);
            rect.anchoredPosition=new Vector2(0f,-10f);
            ContentSizeFitter fit=label.gameObject.AddComponent<ContentSizeFitter>(); fit.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
            ScrollRect scroll=page.AddComponent<ScrollRect>(); scroll.content=rect; scroll.viewport=(RectTransform)page.transform;
            scroll.horizontal=false; scroll.vertical=true; scroll.scrollSensitivity=40f; scroll.movementType=ScrollRect.MovementType.Clamped;
            scroll.verticalNormalizedPosition=1f;
        }

        internal static void EnsureCapacity(SinRastroView view, int count)
        {
            if (view.Contracts.Length >= count || view.Contracts.Length == 0)
                return;
            Transform page = view.Pages[0].transform;
            var content = new GameObject("Lista desplazable de contratos", typeof(RectTransform));
            content.transform.SetParent(page, false);
            RectTransform rect = content.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(.5f, 1f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = new Vector2(.5f, 1f);
            rect.sizeDelta = new Vector2(1080f, count * 255f);
            rect.anchoredPosition = Vector2.zero;
            GameObject template = view.Contracts[0].transform.parent.gameObject;
            int previous = view.Contracts.Length;
            Array.Resize(ref view.Contracts, count);
            Array.Resize(ref view.ContractButtons, count);
            for (int index = 0; index < count; index++)
            {
                GameObject card;
                if (index < previous)
                    card = view.Contracts[index].transform.parent.gameObject;
                else
                {
                    card = UnityEngine.Object.Instantiate(template, content.transform, false);
                    card.name = "Ficha contrato " + (index + 1);
                    view.Contracts[index] = card.GetComponentInChildren<TMP_Text>(true);
                    view.ContractButtons[index] = card.GetComponentInChildren<Button>(true);
                    view.Contracts[index].name = "Descripción contrato " + (index + 1);
                    view.ContractButtons[index].name = "Acción contrato " + (index + 1);
                }
                card.transform.SetParent(content.transform, false);
                RectTransform cardRect = (RectTransform)card.transform;
                cardRect.anchorMin = new Vector2(.5f, 1f);
                cardRect.anchorMax = cardRect.anchorMin;
                cardRect.anchoredPosition = new Vector2(0f, -125f - index * 255f);
            }
            page.gameObject.AddComponent<RectMask2D>();
            page.GetComponent<Image>().raycastTarget = true;
            ScrollRect scroll = page.gameObject.AddComponent<ScrollRect>();
            scroll.content = rect;
            scroll.viewport = (RectTransform)page;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.scrollSensitivity = 40f;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.verticalNormalizedPosition = 1f;
            var rail = new GameObject("Desplazar contratos", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
            rail.transform.SetParent(page.parent, false);
            RectTransform railRect = (RectTransform)rail.transform;
            railRect.anchorMin = new Vector2(.5f, .5f);
            railRect.anchorMax = railRect.anchorMin;
            railRect.anchoredPosition = new Vector2(548f, -58f);
            railRect.sizeDelta = new Vector2(12f, 550f);
            rail.GetComponent<Image>().color = new Color(.1f, .2f, .2f);
            var handle = new GameObject("Indicador", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(rail.transform, false);
            RectTransform handleRect = (RectTransform)handle.transform;
            handleRect.anchorMin = Vector2.zero; handleRect.anchorMax = Vector2.one;
            handleRect.offsetMin = Vector2.zero; handleRect.offsetMax = Vector2.zero;
            handle.GetComponent<Image>().color = new Color(.73f, .56f, .35f);
            Scrollbar bar = rail.GetComponent<Scrollbar>();
            bar.handleRect = (RectTransform)handle.transform;
            bar.targetGraphic = handle.GetComponent<Image>();
            bar.direction = Scrollbar.Direction.BottomToTop;
            scroll.verticalScrollbar = bar;
            rail.transform.SetParent(page, true);
        }
    }
}
