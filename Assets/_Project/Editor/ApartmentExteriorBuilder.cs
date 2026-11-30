using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using Q=AquiNoPasoNada.Editor.QuintaGeometry;
using G=AquiNoPasoNada.Editor.CarnitaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class ApartmentExteriorBuilder
    {
        internal static Transform Create()
        {
            Transform root=Group("Colonia del departamento · Hito 5A");
            Ground(root); Street(root); Courtyard(root); Skyline(root);
            foreach(Collider collider in root.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(collider);
            foreach(Transform item in root.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(item.gameObject,StaticEditorFlags.BatchingStatic);
            return root;
        }
        private static void Ground(Transform root)
        {
            Box("Terreno continuo exterior 320 m",root,new Vector3(0f,-.56f,0f),new Vector3(320f,.3f,320f),Q.Earth,false);
            Box("Calle de colonia",root,new Vector3(-10.2f,-.30f,0f),new Vector3(7.2f,.18f,140f),Q.Asphalt,false);
            foreach(float x in new[]{-5.5f,-14.55f})
            {
                Box("Banqueta continua",root,new Vector3(x,-.11f,0f),new Vector3(1.8f,.22f,140f),Q.Concrete,false);
                for(int index=0;index<55;index++) Box("Junta de banqueta",root,new Vector3(x,.005f,-65f+index*2.4f),new Vector3(1.7f,.006f,.018f),Q.Earth,false);
            }
            Box("Patio posterior continuo",root,new Vector3(2.4f,-.11f,9f),new Vector3(13.4f,.22f,8.3f),Q.Concrete,false);
            Box("Jardín de vecinos",root,new Vector3(6.6f,-.0125f,9f),new Vector3(3.5f,.025f,7f),Q.Grass,false);
            Box("Andador lateral del edificio",root,new Vector3(6f,-.11f,-1f),new Vector3(3f,.22f,12f),Q.Concrete,false);
        }
        private static void Street(Transform root)
        {
            var paint=new[]{Q.Ochre,Q.Rose,Q.Stucco,G.Teal};
            for(int index=0;index<7;index++)
            {
                Transform home=Group("Fachada vecina "+(index+1),root); home.localPosition=new Vector3(-18.2f,0f,-20f+index*6.2f); home.localRotation=Quaternion.Euler(0f,-90f,0f);
                Facade(home,5.7f,3.2f+(index%3)*.85f,5f,paint[index%paint.Length],index==3?"ABARROTES\nDON LALO":null);
            }
            foreach(float z in new[]{-13f,13f,35f})
            {
                Q.Tree(root,new Vector3(-14.7f,0f,z),3.6f+(z>0?.6f:0f));
                Cylinder("Poste de luz",root,new Vector3(-6.5f,2.9f,z+2f),new Vector3(.16f,2.9f,.16f),Q.Concrete);
                Q.Beam("Brazo de luminaria",root,new Vector3(-6.5f,5.4f,z+2f),new Vector3(-8f,5.65f,z+2f),.07f,G.Dark);
                Box("Luminaria de calle",root,new Vector3(-8f,5.63f,z+2f),new Vector3(.5f,.1f,.25f),G.Steel,false);
            }
            for(int line=0;line<3;line++) for(int segment=0;segment<20;segment++)
            {
                float a=-11f+segment*2.4f,b=a+2.4f;
                Q.Beam("Cable aéreo de la colonia",root,new Vector3(-6.4f+line*.22f,5.75f-.3f*Mathf.Sin((a+11f)/48f*Mathf.PI),a),
                    new Vector3(-6.4f+line*.22f,5.75f-.3f*Mathf.Sin((b+11f)/48f*Mathf.PI),b),.018f,G.Dark);
            }
            Q.Pot(root,new Vector3(-5.7f,0f,-.8f)); Q.Pot(root,new Vector3(-5.7f,0f,4.5f));
            Car(root,new Vector3(-11.9f,-.22f,-7.8f));
            for(int index=0;index<9;index++)
            {
                Transform home=Group("Fachada del mismo lado "+index,root); home.localPosition=new Vector3(-2f,0f,index<4?-10f-index*6.5f:16f+(index-4)*6.5f); home.localRotation=Quaternion.Euler(0f,90f,0f);
                Facade(home,5.8f,3.5f+(index%2)*2.5f,5.3f,paint[(index+2)%paint.Length],null);
            }
        }
        private static void Courtyard(Transform root)
        {
            Transform house=Group("Casa al fondo del patio",root); house.localPosition=new Vector3(2.5f,0f,15.8f); Facade(house,10.4f,5.7f,5f,Q.Ochre,null);
            Box("Barda baja del patio",root,new Vector3(1f,.55f,11.5f),new Vector3(10.5f,1.1f,.18f),Q.Stucco,false);
            Box("Remate de barda",root,new Vector3(1f,1.14f,11.5f),new Vector3(10.65f,.12f,.25f),G.Clay,false);
            Box("Portillo del patio",root,new Vector3(2.45f,.68f,11.37f),new Vector3(1.1f,1.35f,.07f),G.Teal,false);
            Q.Tree(root,new Vector3(7.1f,0f,9.1f),4.5f); Q.Pot(root,new Vector3(.2f,0f,6.6f)); Q.Pot(root,new Vector3(4.7f,0f,7.5f));
            foreach(float x in new[]{-2.6f,5.3f})
                Cylinder("Tubo de tendedero",root,new Vector3(x,1.4f,9.8f),new Vector3(.045f,1.4f,.045f),G.Steel);
            Q.Beam("Cuerda de tendedero",root,new Vector3(-2.6f,2.6f,9.8f),new Vector3(5.3f,2.6f,9.8f),.012f,G.Wood);
            for(int index=0;index<5;index++) Box("Ropa limpia del vecino",root,new Vector3(-1.9f+index*1.2f,2.2f,9.8f),new Vector3(.65f,.75f,.02f),index%2==0?G.White:G.Teal,false);
            Transform wing=Group("Edificio lateral del patio",root); wing.localPosition=new Vector3(12.7f,0f,9.8f); wing.localRotation=Quaternion.Euler(0f,90f,0f); Facade(wing,10f,6.3f,6f,Q.Rose,null);
        }
        private static void Facade(Transform root,float width,float height,float depth,Material paint,string shop)
        {
            Box("Cimiento de fachada",root,new Vector3(0f,-.205f,0f),new Vector3(width,.41f,depth),Q.Concrete,false);
            Box("Volumen de fachada aplanada",root,new Vector3(0f,height*.5f,0f),new Vector3(width,height,depth),paint,false);
            Box("Zoclo exterior",root,new Vector3(0f,.23f,-depth*.5f-.015f),new Vector3(width,.46f,.04f),Q.Concrete,false);
            Box("Losa y pretil",root,new Vector3(0f,height+.08f,0f),new Vector3(width+.18f,.16f,depth+.18f),G.White,false);
            Box("Puerta de herrería",root,new Vector3(-width*.25f,1.1f,-depth*.5f-.06f),new Vector3(1.04f,2.2f,.09f),G.Teal,false);
            Q.Window(root,new Vector3(width*.23f,1.8f,-depth*.5f-.07f),new Vector2(width*.35f,1.1f));
            if(height>4.5f) foreach(float x in new[]{-width*.25f,width*.25f}) Q.Window(root,new Vector3(x,height-1.15f,-depth*.5f-.07f),new Vector2(width*.27f,1.1f));
            Q.Tank(root,new Vector3(-width*.3f,height+.18f,.6f));
            Box("Medidor exterior",root,new Vector3(-width*.42f,1.45f,-depth*.5f-.1f),new Vector3(.2f,.31f,.16f),G.Steel,false);
            Q.Beam("Bajada eléctrica",root,new Vector3(-width*.42f,1.6f,-depth*.5f-.14f),new Vector3(-width*.42f,height+.3f,-depth*.5f-.14f),.035f,G.Dark);
            if(!string.IsNullOrEmpty(shop))
            {
                Box("Letrero de abarrotes",root,new Vector3(0f,height-.45f,-depth*.5f-.10f),new Vector3(width-.35f,.7f,.06f),G.White,false);
                Label("Nombre de los abarrotes",root,shop,new Vector3(0f,height-.45f,-depth*.5f-.15f),new Vector2(width-.6f,.61f),1.5f,G.Teal.color);
                for(int stripe=0;stripe<10;stripe++) Box("Toldo de comercio",root,new Vector3(-width*.44f+stripe*width*.098f,2.32f,-depth*.5f-.45f),new Vector3(width*.098f,.07f,.8f),stripe%2==0?G.White:Q.Rose,false);
            }
        }
        private static void Car(Transform root,Vector3 position)
        {
            Transform car=Group("Automóvil de vecino",root); car.localPosition=position;
            Box("Carrocería",car,new Vector3(0f,.55f,0f),new Vector3(1.65f,.52f,3.5f),G.Teal,false);
            Box("Cabina",car,new Vector3(0f,1.05f,-.2f),new Vector3(1.42f,.62f,1.85f),Q.Glass,false);
            Box("Toldo",car,new Vector3(0f,1.4f,-.2f),new Vector3(1.5f,.12f,1.95f),G.Teal,false);
            foreach(float x in new[]{-.83f,.83f}) foreach(float z in new[]{-1.1f,1.1f})
            {
                var wheel=Cylinder("Rueda",car,new Vector3(x,.3f,z),new Vector3(.58f,.10f,.58f),G.Dark); wheel.transform.localRotation=Quaternion.Euler(0f,0f,90f);
            }
            foreach(float x in new[]{-.55f,.55f}) Box("Faro",car,new Vector3(x,.65f,1.76f),new Vector3(.36f,.2f,.025f),G.White,false);
        }
        private static void Skyline(Transform root)
        {
            for(int index=0;index<11;index++) foreach(float z in new[]{-71f,71f})
                Box("Cierre lejano de manzana",root,new Vector3(-40f+index*8f,2.5f+(index%3),z),new Vector3(8.2f,5f+(index%3)*2f,7f),index%2==0?Q.Stucco:Q.Ochre,false);
            foreach(float z in new[]{-42f,-27f,26f,47f}) Q.Tree(root,new Vector3(-9f,0f,z),5f);
        }
    }
}
