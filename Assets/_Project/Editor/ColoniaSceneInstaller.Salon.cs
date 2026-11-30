using System.Linq;
using TMPro;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static partial class ColoniaSceneInstaller
    {
        private static void Salon(Transform world)
        {
            MeshRenderer[] old=world.GetComponentsInChildren<MeshRenderer>(true);
            Material cream=Paint("Aplanado sencillo de salón",new Color(.80f,.775f,.68f),.08f,true),metal=Paint("Herrería económica",new Color(.095f,.16f,.145f),.25f),tile=Paint("Loseta económica de salón",new Color(.72f,.685f,.58f),.20f,false,true);
            tile.SetTextureScale("_BaseMap",new Vector2(53.33f,45f));
            UnityEditor.EditorUtility.SetDirty(tile);
            foreach(var renderer in old)
            {
                if(new[]{"Fachada de acceso","Cornisa de fachada","Muro norte","Murete de acceso","Dintel de puerta doble"}.Contains(renderer.name)) Reface(renderer,cream);
                else if(renderer.name=="Suelo principal 32 x 27") Reface(renderer,tile);
                else if(renderer.name=="Junta de loseta") Hide(renderer);
                else if(renderer.name=="Reja de fachada exterior") Reface(renderer,metal);
            }
            var title=world.GetComponentsInChildren<TMP_Text>(true).First(item=>item.text.Contains("SALÓN LAS BUGAMBILIAS"));
            title.text="Las Bugambilias"; title.fontSize=7f; title.enableAutoSizing=true; title.fontSizeMin=5f; title.fontSizeMax=7f; title.textWrappingMode=TextWrappingModes.NoWrap; title.color=new Color(.98f,.94f,.84f);
            title.rectTransform.sizeDelta=new Vector2(6.6f,.78f); title.transform.position=new Vector3(0f,4.45f,-16.91f);
            title.fontSize=5f; title.fontSizeMin=4f; title.fontSizeMax=5f; title.GetComponent<Renderer>().enabled=true;
            RevisionGeometry.Box("Tablero sólido de Las Bugambilias",art,new Vector3(0f,4.45f,-16.85f),new Vector3(7f,.85f,.06f),metal,false);
            Sign("Recepción de Marisol","Marisol · Recepción",new Vector3(6f,1.04f,-11.08f),new Vector2(2.1f,.38f),2.1f,new Color(.12f,.22f,.17f));
            Sign("Acceso de servicio","Acceso de servicio",new Vector3(16.14f,2.5f,5.8f),new Vector2(2.4f,.4f),2.2f,new Color(.95f,.90f,.76f),new Vector3(0f,90f,0f));
            Model("CajaRefrescos",new Vector3(22.3f,.008f,6.8f),12f);
            Material repair=Paint("Resane de salón",new Color(.67f,.65f,.56f),.04f,true);
            RevisionGeometry.Box("Resane junto al acceso",art,new Vector3(-3.4f,.5f,-13.64f),new Vector3(.8f,.55f,.014f),repair,false);
            TuneSurfaces();
        }
    }
}
