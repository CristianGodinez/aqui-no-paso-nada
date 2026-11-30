using UnityEditor;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.CarnitaGeometry;
using Q = AquiNoPasoNada.Editor.QuintaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class QuintaPartyBuilder
    {
        internal static void Create(Transform root)
        {
            Transform party=Group("Evidencias de cuarenta invitados",root);
            Material bulb=Q.Paint("FocoCalido",new Color(1f,.79f,.43f));
            Q.Beam("Cable de focos de terraza",party,new Vector3(-10.8f,3.04f,5.7f),new Vector3(-.8f,3.04f,5.7f),.018f,G.Dark);
            foreach(float x in new[]{-10.8f,-.8f}) Q.Beam("Anclaje de verbena",party,new Vector3(x,3.04f,5.7f),new Vector3(x,3.2f,5.7f),.02f,G.Dark);
            bulb.EnableKeyword("_EMISSION"); bulb.SetColor("_EmissionColor",new Color(1f,.55f,.2f)*2f); EditorUtility.SetDirty(bulb);
            for(int i=0;i<12;i++)
            {
                float x=-10.5f+i*.85f;
                Cylinder("Portalámpara de terraza",party,new Vector3(x,2.95f,5.7f),new Vector3(.06f,.09f,.06f),G.Dark);
                Shape(PrimitiveType.Sphere,"Foco de verbena",party,new Vector3(x,2.83f,5.7f),new Vector3(.14f,.18f,.14f),bulb);
                if(i%4==0)
                {
                    Transform lamp=Group("Luz cálida de terraza",party); lamp.localPosition=new Vector3(x,2.65f,5.7f);
                    Light light=lamp.gameObject.AddComponent<Light>(); light.type=LightType.Point; light.range=5f; light.intensity=2f;
                    light.color=new Color(1f,.7f,.4f); light.shadows=LightShadows.None;
                }
            }
            G.Sign(party,"PROHIBIDO INVITAR\nA LOS PRIMOS",new Vector3(-1.9f,1.8f,10.83f),new Vector2(2.7f,.8f));
            for(int i=0;i<9;i++) Cylinder("Platos que nadie lavó",party,new Vector3(-10.2f,.65f+i*.025f,7.3f),new Vector3(.33f,.01f,.33f),G.White);
            G.Cooler(party,new Vector3(1.8f,0f,3.8f),G.Yellow);
            for(int i=0;i<3;i++) Box("Control remoto en hielera",party,new Vector3(1.57f+i*.2f,.65f,3.8f),new Vector3(.10f,.035f,.23f),G.Dark,false);
            Label("Hielera sospechosa",party,"AQUÍ NO HAY CERVEZA",new Vector3(1.8f,.78f,3.8f),new Vector2(1.1f,.18f),.55f,G.Dark.color);
        }

    }
}
