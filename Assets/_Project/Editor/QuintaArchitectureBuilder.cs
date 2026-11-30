using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.CarnitaGeometry;
using Q = AquiNoPasoNada.Editor.QuintaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class QuintaArchitectureBuilder
    {
        internal static void Create(Transform root)
        {
            Perimeter(root); HouseAndTerrace(Group("Casa y terraza",root)); Entrance(Group("Entrada y cochera",root));
        }

        private static void Perimeter(Transform root)
        {
            Box("Suelo jugable 24 x 22",root,new Vector3(0f,-.15f,0f),new Vector3(24f,.3f,22f),Q.Concrete);
            foreach(float x in new[]{-12f,12f})
            {
                Box("Barda lateral de block aplanado",root,new Vector3(x,1.25f,0f),new Vector3(.25f,2.5f,22f),Q.Stucco);
                Box("Remate lateral",root,new Vector3(x,2.53f,0f),new Vector3(.33f,.12f,22f),G.Clay);
                Box("Zoclo de barda",root,new Vector3(x>0?11.85f:-11.85f,.22f,0f),new Vector3(.045f,.44f,21.8f),Q.Ochre,false);
            }
            Box("Barda de fondo",root,new Vector3(0f,1.25f,11f),new Vector3(24f,2.5f,.25f),Q.Stucco);
            Box("Frente de cochera",root,new Vector3(-4.4f,1.35f,-11f),new Vector3(15.2f,2.7f,.26f),Q.Rose);
            Box("Frente derecho",root,new Vector3(10.85f,1.35f,-11f),new Vector3(2.3f,2.7f,.26f),Q.Rose);
            foreach(float x in new[]{3.2f,9.7f}) Box("Pilar de acceso",root,new Vector3(x,1.6f,-11f),new Vector3(.4f,3.2f,.4f),Q.Ochre);
        }

        private static void Entrance(Transform root)
        {
            for(int i=0;i<27;i++) Box("Barrote de portón",root,new Vector3(3.55f+i*.22f,1.25f,-11f),new Vector3(.045f,2.5f,.08f),G.Teal);
            foreach(float y in new[]{.2f,1.1f,2.45f}) Box("Travesaño de portón",root,new Vector3(6.4f,y,-11f),new Vector3(6.1f,.075f,.10f),G.Teal);
            GameObject gate=Box("Límite físico del portón cerrado",root,new Vector3(6.4f,1.25f,-11f),new Vector3(6.1f,2.5f,.12f),G.Teal);
            gate.GetComponent<Renderer>().enabled=false;
            Box("Zaguán de entrada",root,new Vector3(6.4f,.012f,-8.8f),new Vector3(6.4f,.02f,4.1f),G.Sand,false);
            Box("Número de propiedad",root,new Vector3(10.7f,1.75f,-11.16f),new Vector3(.8f,.5f,.06f),G.White,false);
            Label("Número 24",root,"24",new Vector3(10.7f,1.75f,-11.20f),new Vector2(.7f,.42f),2f,G.Dark.color);
            Box("Medidor eléctrico",root,new Vector3(2.8f,1.5f,-11.18f),new Vector3(.25f,.36f,.12f),G.Steel,false);
            G.Table("Banco de recibidor",root,new Vector3(9.9f,.48f,-8.4f),new Vector2(1.5f,.6f),G.Wood);
            Q.Pot(root,new Vector3(10.8f,0f,-6.4f)); Q.Pot(root,new Vector3(3.5f,0f,-9.7f));
            Transform garage=Group("Cochera doméstica",root);
            Box("Huella de estacionamiento",garage,new Vector3(-6.5f,.006f,-7.6f),new Vector3(8.8f,.008f,5.1f),Q.Concrete,false);
            foreach(float x in new[]{-10.2f,-3f}) Box("Marca de cochera",garage,new Vector3(x,.013f,-7.5f),new Vector3(.07f,.005f,4.4f),G.White,false);
            Transform car=Group("Automóvil estacionado",garage); car.localPosition=new Vector3(-7.6f,0f,-8f); car.localRotation=Quaternion.Euler(0f,90f,0f);
            Box("Carrocería",car,new Vector3(0f,.55f,0f),new Vector3(1.65f,.52f,3.5f),G.Blue);
            Box("Cabina",car,new Vector3(0f,1.05f,-.2f),new Vector3(1.42f,.62f,1.85f),Q.Glass);
            Box("Toldo",car,new Vector3(0f,1.4f,-.2f),new Vector3(1.5f,.12f,1.95f),G.Blue,false);
            foreach(float x in new[]{-.83f,.83f})
            foreach(float z in new[]{-1.1f,1.1f})
            {
                GameObject wheel=Cylinder("Rueda",car,new Vector3(x,.3f,z),new Vector3(.58f,.10f,.58f),G.Dark);
                wheel.transform.localRotation=Quaternion.Euler(0f,0f,90f);
            }
            foreach(float x in new[]{-.55f,.55f}) Box("Faro",car,new Vector3(x,.65f,1.76f),new Vector3(.36f,.2f,.025f),G.White,false);
        }

        private static void HouseAndTerrace(Transform root)
        {
            Box("Casa de la quinta",root,new Vector3(-5.7f,1.65f,9.7f),new Vector3(11f,3.3f,2.4f),Q.Rose);
            Box("Azotea y pretil",root,new Vector3(-5.7f,3.47f,9.7f),new Vector3(11.2f,.34f,2.6f),G.White);
            Q.Tank(root,new Vector3(-8.7f,3.65f,9.8f));
            Box("Puerta de la casa",root,new Vector3(-6f,1.075f,8.44f),new Vector3(1.02f,2.15f,.16f),G.Teal);
            Box("Marco de puerta",root,new Vector3(-6f,2.22f,8.38f),new Vector3(1.25f,.14f,.2f),G.White,false);
            Q.Window(root,new Vector3(-9f,1.7f,8.43f),new Vector2(1.5f,1.25f));
            Q.Window(root,new Vector3(-3.05f,1.7f,8.43f),new Vector2(2f,1.25f));
            Box("Techo de terraza",root,new Vector3(-5.8f,3.25f,6.45f),new Vector3(11.2f,.17f,4.3f),G.Clay);
            for(int i=0;i<23;i++) Box("Nervadura de cubierta",root,new Vector3(-11.15f+i*.48f,3.36f,6.45f),new Vector3(.055f,.08f,4.3f),Q.Ochre,false);
            foreach(float x in new[]{-10.9f,-5.7f,-.5f})
                Box("Columna de terraza",root,new Vector3(x,1.6f,4.55f),new Vector3(.22f,3.2f,.22f),Q.Stucco);
            Box("Viga frontal de terraza",root,new Vector3(-5.7f,3.10f,4.55f),new Vector3(10.8f,.22f,.25f),G.Wood,false);
            Box("Loseta de terraza",root,new Vector3(-5.7f,.006f,6.5f),new Vector3(11f,.01f,3.9f),G.Cream,false);
            G.Table("Mesa de bebidas de terraza",root,new Vector3(-6.8f,.83f,6.7f),new Vector2(3.2f,1.1f),G.Teal);
            G.Cooler(root,new Vector3(-10.2f,0f,7.3f),G.Red);
            G.Table("Banca familiar",root,new Vector3(-2.4f,.48f,7.4f),new Vector2(2.2f,.55f),G.Wood);
            Q.Pot(root,new Vector3(-.95f,0f,8.0f));
        }
    }
}
