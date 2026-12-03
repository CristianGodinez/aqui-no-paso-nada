using TMPro;
using UnityEngine;
using static AquiNoPasoNada.UI.SinRastroStyle;

namespace AquiNoPasoNada.UI
{
    public static partial class SinRastroShell
    {
        private static void CreateHelp(SinRastroView view,Transform body)
        {
            view.HelpPanel=AppUi.Panel("Ayuda SinRastro",body,Vector2.zero,new Vector2(1210f,800f),Cream,true);
            Transform shade=AppUi.Panel("Sombra ayuda",body,Vector2.zero,new Vector2(1780f,960f),new Color(.02f,.05f,.03f,.8f),true).transform;
            view.HelpPanel.transform.SetParent(shade,false);
            Transform header=AppUi.Panel("Cabecera ayuda",view.HelpPanel.transform,new Vector2(0f,342f),new Vector2(1210f,116f),Green,true).transform;
            Heading("Título ayuda",header,"Ayuda y controles",Vector2.zero,new Vector2(1120f,90f),38f,true);
            Text("Controles de partida",view.HelpPanel.transform,"WASD · Mover     Mouse · Mirar\nShift · Correr     Espacio · Saltar     Ctrl · Agacharse\n\n1 · Bolsa     2 · Esponja     3 · Trapeador\nE · Recoger residuos o muebles\nE cerca del destino · Colocar     E fuera · Soltar con físicas\nClic mantenido · Limpiar, recorriendo la superficie\n\nR · Resaltar tareas pendientes\nTab · Objetivos, extras y pistas\nEsc · SinRastro / Continuar",new Vector2(0f,15f),new Vector2(1080f,510f),28f,TextAlignmentOptions.Left);
            view.CloseHelp=Button("Cerrar ayuda",view.HelpPanel.transform,"Volver",new Vector2(0f,-320f),new Vector2(490f,70f));
            view.HelpPanel=shade.gameObject; view.HelpPanel.SetActive(false);
        }
        public static void CreateOptions(SinRastroView view,Transform body)
        {
            view.OptionsPanel=AppUi.Panel("Página Opciones",body,new Vector2(0f,-80f),new Vector2(1640f,680f),Card,true);
            Transform page=view.OptionsPanel.transform;
            Heading("Título Opciones",page,"Opciones",new Vector2(0f,302f),new Vector2(1530f,75f),56f);
            view.Sensitivity=AppUi.Slider("Sensibilidad",page,"Sensibilidad del mouse",190f,.01f,1f);
            view.Master=AppUi.Slider("Volumen general",page,"Volumen general",80f,0f,1f);
            view.Effects=AppUi.Slider("Volumen efectos",page,"Efectos",-30f,0f,1f);
            view.Music=AppUi.Slider("Volumen música",page,"Música de fondo · 0 para silenciar",-140f,0f,1f);
            view.Fullscreen=AppUi.Toggle("Pantalla completa",page,"Pantalla completa / ventana",new Vector2(-10f,-235f));
            view.Fullscreen.GetComponent<UnityEngine.UI.Image>().color=Cream;
            view.Fullscreen.targetGraphic.color=Green; view.Fullscreen.graphic.color=Yellow;
            DarkText(page);
            view.ApplyOptions=Button("Aplicar opciones",page,"Aplicar y guardar",new Vector2(280f,-300f),new Vector2(430f,60f),true);
            view.BackOptions=Button("Volver de opciones",page,"Volver",new Vector2(-280f,-300f),new Vector2(430f,60f)); view.OptionsPanel.SetActive(false);
            Button("Silenciar música",page,"Silenciar",new Vector2(690f,-140f),new Vector2(200f,60f)).onClick.AddListener(()=>{view.Music.value=0f;view.ApplyOptions.onClick.Invoke();});
        }
        private static void CreateStart(SinRastroView view,Transform body)
        {
            view.StartPanel=AppUi.Panel("Inicio SinRastro",body,new Vector2(0f,-80f),new Vector2(1640f,680f),Card,true);
            Text("Bienvenida SinRastro",view.StartPanel.transform,"AQUÍ NO PASÓ NADA",new Vector2(0f,210f),new Vector2(1160f,85f),46f,TextAlignmentOptions.Center);
            Text("Texto de bienvenida",view.StartPanel.transform,"Tu empresa de limpieza discreta.\nContratos, mejoras y cada rincón del jale guardados.",new Vector2(0f,80f),new Vector2(1100f,125f),30f,TextAlignmentOptions.Center);
            view.NewGame=Button("Partida nueva",view.StartPanel.transform,"Partida nueva",new Vector2(-250f,-100f),new Vector2(430f,80f));
            view.Continue=Button("Continuar partida",view.StartPanel.transform,"Continuar",new Vector2(250f,-100f),new Vector2(430f,80f),true);
            Text("Nota de progreso",view.StartPanel.transform,"Cada contrato conserva su checkpoint.\nPuedes continuar una misión o reiniciarla con confirmación.",new Vector2(0f,-240f),new Vector2(1100f,110f),25f,TextAlignmentOptions.Center);
            view.ResetPanel=AppUi.Panel("Confirmar partida nueva",body,Vector2.zero,new Vector2(1210f,720f),Cream,true);
            Text("Aviso de reinicio",view.ResetPanel.transform,"¿INICIAR PARTIDA NUEVA?\n\nSe reiniciarán saldo, contratos, mensajes y mejoras.\nLos checkpoints de la partida anterior quedan separados.",new Vector2(0f,70f),new Vector2(1200f,270f),32f,TextAlignmentOptions.Center);
            view.CancelReset=Button("Cancelar nueva partida",view.ResetPanel.transform,"Conservar partida",new Vector2(-300f,-180f),new Vector2(470f,75f));
            view.ConfirmReset=Button("Confirmar nueva partida",view.ResetPanel.transform,"Sí, empezar de cero",new Vector2(300f,-180f),new Vector2(470f,75f));
            Transform resetShade=AppUi.Panel("Sombra nueva partida",body,Vector2.zero,new Vector2(1780f,960f),new Color(.02f,.05f,.03f,.8f),true).transform;
            view.ResetPanel.transform.SetParent(resetShade,false); view.ResetPanel=resetShade.gameObject;
        }
        private static void CreateDialog(SinRastroView view,Transform body)
        {
            view.DialogPanel=AppUi.Panel("Confirmación SinRastro",body,Vector2.zero,new Vector2(1210f,720f),Cream,true);
            Transform scrim=AppUi.Panel("Sombra del diálogo",body,Vector2.zero,new Vector2(1780f,960f),new Color(.02f,.05f,.03f,.8f),true).transform;
            view.DialogPanel.transform.SetParent(scrim,false);
            Transform header=AppUi.Panel("Cabecera confirmación",view.DialogPanel.transform,new Vector2(0f,302f),new Vector2(1210f,116f),Green,true).transform;
            view.DialogTitle=Text("Título confirmación",header,string.Empty,Vector2.zero,new Vector2(1120f,96f),38f,TextAlignmentOptions.Center,true);
            view.DialogMessage=Text("Detalle confirmación",view.DialogPanel.transform,string.Empty,new Vector2(0f,10f),new Vector2(1080f,418f),29f,TextAlignmentOptions.Center);
            view.DialogCancel=Button("Cancelar confirmación",view.DialogPanel.transform,"Cancelar",new Vector2(-280f,-270f),new Vector2(490f,80f));
            view.DialogConfirm=Button("Confirmar operación",view.DialogPanel.transform,"Confirmar",new Vector2(280f,-270f),new Vector2(490f,80f),true);
            view.DialogPanel=scrim.gameObject; view.DialogPanel.SetActive(false); view.ResetPanel.SetActive(false);
        }
    }
}
