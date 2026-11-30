using UnityEngine;
using UnityEngine.Rendering;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.CarnitaGeometry;
using Q = AquiNoPasoNada.Editor.QuintaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class NeighborhoodBuilder
    {
        internal static void Create(Transform root, Bounds property)
        {
            Transform world=Group("Entorno no jugable · colonia",root);
            world.localPosition=Vector3.down*.05f;
            GameObject terrain=Box("Terreno continuo 400 m",world,new Vector3(0f,-.5f,0f),new Vector3(400f,1f,400f),Q.Earth);
            terrain.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
            float street=property.min.z-5f;
            Box("Calle de la colonia",world,new Vector3(0f,-.015f,street),new Vector3(300f,.06f,6f),Q.Asphalt);
            foreach(float side in new[]{-1f,1f})
            {
                Box("Banqueta continua",world,new Vector3(0f,.045f,street+side*3.7f),new Vector3(300f,.17f,1.4f),Q.Concrete);
                Box("Guarnición de banqueta",world,new Vector3(0f,.065f,street+side*3.06f),new Vector3(300f,.21f,.16f),G.White);
            }
            for(int i=0;i<11;i++)
            {
                float x=-70f+i*14f;
                House(world,new Vector3(x,0f,street-10f),i,180f);
                if(i%2==0) Q.Tree(world,new Vector3(x+5f,0f,street-4.5f),5f);
            }
            foreach(float side in new[]{-1f,1f})
            for(int i=0;i<4;i++)
            {
                Transform neighbor=Group("Propiedad colindante",world);
                neighbor.localPosition=new Vector3(side*(property.extents.x+7f),0f,-3f+i*12f);
                neighbor.localRotation=Quaternion.Euler(0f,side*90f,0f);
                House(neighbor,Vector3.zero,i+2);
                Q.Tree(world,new Vector3(side*(property.extents.x+17f),0f,i*13f),5.5f);
            }
            for(int i=0;i<5;i++) House(world,new Vector3(-30f+i*14f,0f,property.max.z+15f),i+1);
            foreach(float x in new[]{-18f,18f})
            {
                Cylinder("Poste de instalaciones",world,new Vector3(x,3.6f,street+3.6f),new Vector3(.22f,3.6f,.22f),Q.Concrete);
                Q.Beam("Cable aéreo",world,new Vector3(x,7f,street+3.6f),new Vector3(-x,7f,street+3.6f),.025f,G.Dark);
            }
            Cylinder("Poste de nomenclatura",world,new Vector3(12.8f,1.15f,property.min.z-.7f),new Vector3(.07f,1.15f,.07f),G.Steel);
            G.Sign(world,"CALLE DEL MEZQUITE",new Vector3(14f,2.3f,property.min.z-.7f),new Vector2(2.8f,.4f));
        }

        private static void House(Transform root, Vector3 position, int variation, float yaw=0f)
        {
            Transform house=Group("Fachada vecina",root); house.localPosition=position; house.localRotation=Quaternion.Euler(0f,yaw,0f);
            Material paint=variation%3==0?Q.Ochre:variation%3==1?Q.Rose:Q.Stucco;
            float height=3.3f+(variation%3)*.45f;
            Box("Terreno de propiedad vecina",house,new Vector3(0f,-.06f,1f),new Vector3(13.6f,.12f,12f),Q.Concrete);
            foreach(float x in new[]{-6.7f,6.7f}) Box("Barda de propiedad vecina",house,new Vector3(x,.95f,1.5f),new Vector3(.16f,1.9f,11.5f),Q.Stucco);
            Box("Barda trasera vecina",house,new Vector3(0f,.95f,7.2f),new Vector3(13.6f,1.9f,.16f),Q.Stucco);
            Box("Volumen de vivienda",house,new Vector3(0f,height*.5f,0f),new Vector3(9f,height,6f),paint);
            Box("Pretil de azotea",house,new Vector3(0f,height+.2f,0f),new Vector3(9.2f,.4f,6.2f),G.White);
            Box("Portón vecino",house,new Vector3(-2.3f,1.1f,-3.06f),new Vector3(2.8f,2.2f,.12f),G.Teal);
            for(int i=0;i<9;i++) Box("Lámina de portón",house,new Vector3(-3.5f+i*.3f,1.1f,-3.14f),new Vector3(.025f,2.1f,.03f),G.Dark,false);
            Q.Window(house,new Vector3(1.65f,1.65f,-3.08f),new Vector2(1.7f,1.1f));
            Q.Tank(house,new Vector3(2.3f,height+.4f,.8f));
            Box("Zoclo vecino",house,new Vector3(0f,.25f,-3.04f),new Vector3(9f,.5f,.08f),Q.Concrete,false);
        }
    }
}
