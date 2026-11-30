using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static AquiNoPasoNada.UI.SinRastroStyle;

namespace AquiNoPasoNada.UI
{
    public static partial class SinRastroShell
    {
        private static void CreateContracts(SinRastroView view)
        {
            Transform page=view.Pages[0].transform;
            Heading("Encabezado contratos",page,"Contratos",new Vector2(-370f,295f),new Vector2(900f,88f),62f);
            view.SectionProgress=Text("Resumen de contratos",page,string.Empty,new Vector2(520f,290f),new Vector2(600f,50f),27f,TextAlignmentOptions.Right);
            view.Contracts=new TMP_Text[3]; view.ContractStates=new TMP_Text[3]; view.ContractSelectors=new Button[3]; view.ContractButtons=new Button[3]; view.RestartContracts=new Button[3];
            for(int index=0;index<3;index++)
            {
                Button card=Button("Seleccionar contrato "+(index+1),page,string.Empty,new Vector2(-530f,177.5f-index*150f),new Vector2(580f,135f)); view.ContractSelectors[index]=card;
                Icon(card.transform,index+5,new Vector2(-240f,0f));
                view.Contracts[index]=Heading("Descripción contrato "+(index+1),card.transform,string.Empty,new Vector2(43f,20f),new Vector2(440f,80f),34f);
                view.ContractStates[index]=Text("Estado contrato "+(index+1),card.transform,string.Empty,new Vector2(43f,-46f),new Vector2(440f,32f),24f);
            }
            Transform detail=Surface("Detalle del contrato",page,new Vector2(310f,-24f),new Vector2(1020f,538f),Card).transform;
            detail.gameObject.AddComponent<Mask>().showMaskGraphic=true;
            GameObject banner=new GameObject("Imagen del contrato",typeof(RectTransform),typeof(RawImage)); banner.transform.SetParent(detail,false); AppUi.Place(banner,new Vector2(0f,194f),new Vector2(1017f,150f));
            view.ContractImage=banner.GetComponent<RawImage>(); view.ContractImage.raycastTarget=false;
            AppUi.Panel("Fondo sólido título contrato",detail,new Vector2(0f,57f),new Vector2(1017f,124f),Green);
            view.ContractClient=Heading("Cliente seleccionado",detail,string.Empty,new Vector2(0f,99f),new Vector2(960f,28f),21f,true);
            view.ContractTitle=Heading("Título contrato seleccionado",detail,string.Empty,new Vector2(0f,38f),new Vector2(960f,84f),36f,true);
            view.ContractState=Text("Estado seleccionado",detail,string.Empty,new Vector2(-250f,-38f),new Vector2(460f,58f),22f);
            view.ContractReward=Heading("Pago contrato seleccionado",detail,string.Empty,new Vector2(255f,-23f),new Vector2(440f,38f),27f);
            view.ContractExtras=Text("Extras contrato seleccionado",detail,string.Empty,new Vector2(255f,-60f),new Vector2(440f,40f),23f);
            view.ContractProgress=Text("Progreso guardado seleccionado",detail,string.Empty,new Vector2(0f,-113f),new Vector2(960f,54f),22f);
            view.ContractSavedPercent=Text("Porcentaje guardado",detail,string.Empty,new Vector2(425f,-100f),new Vector2(110f,34f),25f,TextAlignmentOptions.Right); view.ContractSavedPercent.fontStyle=FontStyles.Bold;
            Transform track=AppUi.Panel("Fondo progreso guardado",detail,new Vector2(0f,-143f),new Vector2(960f,6f),Border).transform;
            view.ContractProgressFill=AppUi.Panel("Relleno progreso guardado",track,Vector2.zero,new Vector2(960f,6f),new Color32(61,119,87,255)).GetComponent<Image>();
            view.ContractProgressFill.rectTransform.pivot=new Vector2(0f,.5f); view.ContractProgressFill.rectTransform.anchoredPosition=new Vector2(-480f,0f);
            view.ContractDescription=Text("Descripción seleccionada",detail,string.Empty,new Vector2(0f,-173f),new Vector2(960f,54f),21f);
            for(int index=0;index<3;index++)
            {
                view.ContractButtons[index]=Button("Acción contrato "+(index+1),detail,"Aceptar y comenzar",new Vector2(-252f,-235f),new Vector2(455f,62f),true);
                view.RestartContracts[index]=Button("Reiniciar contrato "+(index+1),detail,"Desde cero",new Vector2(340f,-235f),new Vector2(270f,62f));
            }
        }
        private static void CreateShop(SinRastroView view)
        {
            Transform page=view.Pages[1].transform;
            Heading("Encabezado Tiendita",page,"Tiendita",new Vector2(-370f,295f),new Vector2(900f,88f),62f);
            Text("Ayuda Tiendita",page,"Mejoras permanentes",new Vector2(520f,290f),new Vector2(600f,50f),27f,TextAlignmentOptions.Right);
            view.Upgrades=new TMP_Text[5]; view.UpgradeLevels=new TMP_Text[5]; view.UpgradeSelectors=new Button[5]; view.UpgradeButtons=new Button[5];
            string[] names={"Esponja","Trapeador","Bolsa","Guantes","Detector de mugre"};
            for(int index=0;index<5;index++)
            {
                Button card=Button("Seleccionar rama "+(index+1),page,string.Empty,new Vector2(-530f,196f-index*110f),new Vector2(580f,98f)); view.UpgradeSelectors[index]=card;
                Icon(card.transform,index,new Vector2(-240f,0f));
                view.Upgrades[index]=Heading("Descripción mejora "+(index+1),card.transform,names[index],new Vector2(43f,21f),new Vector2(440f,40f),30f);
                view.UpgradeLevels[index]=Text("Nivel rama "+(index+1),card.transform,string.Empty,new Vector2(43f,-22f),new Vector2(440f,35f),25f);
            }
            Transform detail=Surface("Comparación de mejoras",page,new Vector2(310f,-24f),new Vector2(1020f,538f),Card).transform;
            Transform header=AppUi.Panel("Cabecera mejora",detail,new Vector2(0f,206f),new Vector2(1017f,126f),Green).transform;
            view.UpgradeSubtitle=Text("Rama y nivel seleccionados",header,string.Empty,new Vector2(-60f,30f),new Vector2(840f,36f),25f,TextAlignmentOptions.Left,true);
            view.UpgradeTitle=Heading("Mejora seleccionada",header,string.Empty,new Vector2(0f,-23f),new Vector2(960f,62f),42f,true);
            view.UpgradeTierPips=new Image[3];
            for(int index=0;index<3;index++) { GameObject pip=Surface("Nivel de mejora "+(index+1),header,new Vector2(402f+index*32f,30f),new Vector2(25f,12f),Selected,3f); pip.GetComponent<SinRastroSurface>().Thickness=0f; view.UpgradeTierPips[index]=pip.GetComponent<Image>(); }
            Transform current=ComparisonColumn(detail,"Actual",-245f,Cream),next=ComparisonColumn(detail,"Siguiente nivel",245f,Selected);
            view.UpgradeCurrentName=Text("Nombre mejora actual",current,string.Empty,new Vector2(0f,32f),new Vector2(430f,47f),22f);
            view.UpgradeNextName=Text("Nombre mejora siguiente",next,string.Empty,new Vector2(0f,32f),new Vector2(430f,47f),22f);
            view.UpgradeCurrentStats=Heading("Estadísticas actuales",current,string.Empty,new Vector2(0f,-35f),new Vector2(430f,104f),28f);
            view.UpgradeNextStats=Heading("Estadísticas siguientes",next,string.Empty,new Vector2(0f,-35f),new Vector2(430f,104f),28f);
            view.UpgradePrice=Heading("Precio de la mejora",detail,string.Empty,new Vector2(-270f,-145f),new Vector2(420f,65f),36f);
            view.UpgradeAvailability=Text("Disponibilidad mejora",detail,string.Empty,new Vector2(0f,-224f),new Vector2(960f,54f),23f);
            for(int index=0;index<5;index++) view.UpgradeButtons[index]=Button("Comprar mejora "+(index+1),detail,"Comprar mejora",new Vector2(280f,-145f),new Vector2(390f,76f),true);
        }
        private static Transform ComparisonColumn(Transform parent,string name,float x,Color fill)
        {
            Transform column=Surface("Tarjeta "+name,parent,new Vector2(x,25f),new Vector2(470f,208f),fill,10f).transform; column.GetComponent<SinRastroSurface>().Thickness=0f;
            Text("Título "+name,column,name,new Vector2(0f,80f),new Vector2(430f,35f),25f); return column;
        }
    }
}
