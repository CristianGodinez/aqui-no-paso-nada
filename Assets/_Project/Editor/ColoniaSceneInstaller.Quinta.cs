using System.Linq;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;

namespace AquiNoPasoNada.Editor
{
    public static partial class ColoniaSceneInstaller
    {
        private static void Quinta(Transform world)
        {
            MeshRenderer[] old=world.GetComponentsInChildren<MeshRenderer>(true);
            foreach(var renderer in old.Where(item=>new[]{"Barda lateral de block aplanado","Barda de fondo","Frente de cochera","Frente derecho","Remate lateral","Zoclo de barda","Loseta del patio social","Loseta de terraza","Huella de estacionamiento","Marca de cochera","Zaguán de entrada","Arbusto de jardinera"}.Contains(item.name))) Hide(renderer);
            ColoniaBlockWall.Create(art,"Barda poniente",new Vector3(-12f,0f,0f),22f,2.4f,90f);
            ColoniaBlockWall.Create(art,"Barda oriente",new Vector3(12f,0f,0f),22f,2.4f,90f);
            ColoniaBlockWall.Create(art,"Barda norte",new Vector3(0f,0f,11f),24f,2.4f,0f);
            ColoniaBlockWall.Create(art,"Barda frontal izquierda",new Vector3(-4.4f,0f,-11f),15.2f,2.6f,0f);
            ColoniaBlockWall.Create(art,"Barda frontal derecha",new Vector3(10.85f,0f,-11f),2.3f,2.6f,0f);
            Material concrete=Paint("Firme de cochera",new Color(.52f,.53f,.50f),.07f,true),cream=Paint("Aplanado de quinta",new Color(.80f,.76f,.64f),.10f,true),metal=Paint("Herrería económica",new Color(.095f,.16f,.145f),.25f);
            concrete.SetTextureScale("_BaseMap",new Vector2(24f,24f)); concrete.SetTextureScale("_BumpMap",new Vector2(24f,24f)); UnityEditor.EditorUtility.SetDirty(concrete);
            foreach(var renderer in old.Where(item=>item.name=="Suelo jugable 24 x 22" || item.name=="Base de mampostería del asador")) Reface(renderer,concrete);
            foreach(var renderer in old.Where(item=>item.name=="Casa de la quinta" || item.name=="Bodega de servicio" || item.name=="Pilar de acceso")) Reface(renderer,cream);
            foreach(var renderer in old.Where(item=>item.name=="Barrote de portón" || item.name=="Travesaño de portón")) Reface(renderer,metal);
            Box("Firme de patio y pasos",art,new Vector3(-3.9f,.006f,.025f),new Vector3(12.0f,.01f,9.05f),concrete,false);
            Box("Firme de cochera visible",art,new Vector3(-4.4f,.006f,-7.6f),new Vector3(14.8f,.01f,5.1f),concrete,false);
            Material tile=Paint("Cerámica sencilla de terraza",new Color(.77f,.70f,.56f),.23f,false,true); tile.SetTextureScale("_BaseMap",new Vector2(18f,6.5f));
            UnityEditor.EditorUtility.SetDirty(tile);
            Box("Vitropiso bajo terraza",art,new Vector3(-5.7f,.006f,6.5f),new Vector3(11f,.01f,3.9f),tile,false);
            GameObject ramp=Box("Rampa de banqueta a cochera",art,new Vector3(6.4f,.025f,-11.8f),new Vector3(6.0f,.10f,2.7f),concrete,false); ramp.transform.localRotation=Quaternion.Euler(-2.2f,0f,0f);
            Transform previous=world.GetComponentsInChildren<Transform>(true).Single(item=>item.name=="Automóvil estacionado");
            foreach(var renderer in previous.GetComponentsInChildren<MeshRenderer>(true)) Hide(renderer);
            foreach(Collider collider in previous.GetComponentsInChildren<Collider>(true)) collider.enabled=false;
            ParkCar(Model("Vocho",new Vector3(-.8f,.014f,-8.5f),130f).transform);
            QuintaLightingAndView();
            foreach(var renderer in old.Where(item=>new[]{"Lavadero de concreto","Soporte de lavadero","Pileta","Estría de lavadero"}.Contains(item.name)))
            {
                Hide(renderer); Collider collider=renderer.GetComponent<Collider>(); if(collider!=null) collider.enabled=false;
            }
            Model("Lavadero",new Vector3(9.5f,.45f,6.0f),180f);
            foreach(float x in new[]{8.98f,10.02f}) Box("Soporte de lavadero integrado",art,new Vector3(x,.225f,6f),new Vector3(.18f,.45f,.7f),concrete,true);
            Model("CajaRefrescos",new Vector3(-9.15f,.014f,7.6f),-20f);
            Model("Block",new Vector3(10.75f,.014f,6.15f),5f); Model("Block",new Vector3(10.73f,.217f,6.14f),-3f);
            var leaves=Paint("Vegetación irregular",new Color(.29f,.37f,.18f),.03f,true);
            for(int index=0;index<8;index++)
            {
                float height=.45f+(index%3)*.19f; var bush=Shape(PrimitiveType.Sphere,"Vegetación de distintas edades",art,new Vector3(11.15f+(index%2)*.12f,.48f+height*.35f,-1.7f+index*.76f),new Vector3(.45f+(index%3)*.18f,height,.55f+(index%2)*.27f),leaves);
                bush.transform.localRotation=Quaternion.Euler(0f,index*41f,0f);
            }
            QuintaGeometry.Pot(art,new Vector3(10.5f,0f,4.8f));
            Box("Reparación de aplanado",art,new Vector3(-11.875f,.57f,-5.2f),new Vector3(.015f,.43f,.82f),Paint("Resane de cemento",new Color(.66f,.66f,.60f),.04f,true),false);
            TuneSurfaces();
        }
    }
}
