using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.CarnitaGeometry;
using Q = AquiNoPasoNada.Editor.QuintaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class QuintaSocialBuilder
    {
        internal static void Create(Transform root)
        {
            Patio(Group("Patio principal de la quinta",root)); Grill(Group("Asador y preparación",root)); Garden(Group("Jardín y servicio",root));
        }

        private static void Patio(Transform root)
        {
            for(int x=0;x<16;x++)
            for(int z=0;z<12;z++)
                Box("Loseta del patio social",root,new Vector3(-9.625f+x*.75f,.006f,-4.275f+z*.75f),new Vector3(.735f,.01f,.735f),G.Sand,false);
            Q.FoldingTable(root,"Mesa plegable principal",new Vector3(-5.5f,.83f,-1f),new Vector2(3f,1.3f),G.White);
            Q.FoldingTable(root,"Mesa plegable de invitados",new Vector3(-4.8f,.83f,2f),new Vector2(3.2f,1.4f),G.White);
            foreach(Vector3 position in new[]{new Vector3(-5.5f,.884f,-1f),new Vector3(-4.8f,.884f,2f)})
                Box("Camino de mesa",root,position,new Vector3(.52f,.005f,1.25f),G.Red,false);
            G.Cooler(root,new Vector3(-8.5f,0f,-.1f),G.Blue);
            G.Table("Banca del patio",root,new Vector3(-10.7f,.48f,.8f),new Vector2(.6f,2.2f),G.Wood);
            Box("Bocina de verbena fija",root,new Vector3(-10.6f,.7f,3.6f),new Vector3(.65f,1.4f,.48f),G.Dark);
            foreach(float y in new[]{.45f,1.05f})
            {
                GameObject speaker=Cylinder("Cono de bocina",root,new Vector3(-10.6f,y,3.35f),new Vector3(.42f,.01f,.42f),G.Steel);
                speaker.transform.localRotation=Quaternion.Euler(90f,0f,0f);
            }
            Q.Pot(root,new Vector3(-11.2f,0f,-3.4f));
        }

        private static void Grill(Transform root)
        {
            Box("Base de mampostería del asador",root,new Vector3(5.9f,.44f,8.8f),new Vector3(2.5f,.88f,1.3f),Q.Concrete);
            Box("Hueco de leña",root,new Vector3(5.9f,.41f,8.135f),new Vector3(1.4f,.55f,.035f),G.Dark,false);
            for(int row=0;row<4;row++)
            for(int column=0;column<8;column++)
                Box("Ladrillo del asador",root,new Vector3(4.82f+column*.31f,.12f+row*.22f,8.12f),new Vector3(.29f,.20f,.055f),G.Clay,false);
            Box("Lecho de carbón",root,new Vector3(5.9f,.98f,8.8f),new Vector3(2.3f,.12f,1.2f),G.Dark);
            for(int i=0;i<12;i++)
            {
                Box("Barra de parrilla",root,new Vector3(4.84f+i*.19f,1.035f,8.8f),new Vector3(.035f,.035f,1.15f),G.Steel,false);
                Shape(PrimitiveType.Sphere,"Carbón apagado",root,new Vector3(4.9f+i*.18f,1.004f,8.6f+(i%3)*.2f),new Vector3(.14f,.08f,.16f),G.Dark);
            }
            Box("Respaldo del asador",root,new Vector3(5.9f,1.8f,9.5f),new Vector3(2.65f,1.8f,.16f),Q.Ochre);
            Box("Campana del asador",root,new Vector3(5.9f,2.65f,8.95f),new Vector3(2.8f,.35f,1.5f),Q.Concrete);
            Box("Chimenea de mampostería",root,new Vector3(5.9f,3.4f,9.3f),new Vector3(.65f,1.3f,.65f),G.Clay);
            G.Table("Mesa de preparación",root,new Vector3(3.9f,.98f,6.7f),new Vector2(2.2f,.85f),G.Steel);
            Box("Tabla para carne",root,new Vector3(3.25f,1.037f,6.75f),new Vector3(.55f,.015f,.5f),G.Wood,false);
            foreach(float x in new[]{4.8f,5.3f,6.5f})
            {
                Q.Beam("Gancho de utensilio",root,new Vector3(x,1.8f,9.38f),new Vector3(x,2.1f,9.38f),.025f,G.Steel);
                Shape(PrimitiveType.Sphere,"Utensilio de cocina colgado",root,new Vector3(x,1.72f,9.36f),new Vector3(.14f,.2f,.04f),G.Steel);
            }
            Q.Beam("Barra de utensilios",root,new Vector3(4.65f,2.1f,9.4f),new Vector3(6.7f,2.1f,9.4f),.04f,G.Steel);
            G.Sign(root,"EL ASADOR ES DEL TÍO\nLA RESPONSABILIDAD, DE NADIE",new Vector3(3.5f,1.8f,10.83f),new Vector2(2.7f,.85f));
        }

        private static void Garden(Transform root)
        {
            Box("Jardín de la quinta",root,new Vector3(8.1f,.003f,1.1f),new Vector3(6.5f,.01f,8.1f),Q.Grass,false);
            Box("Jardinera lateral",root,new Vector3(11.2f,.2f,1.3f),new Vector3(.85f,.4f,7f),G.Clay);
            Box("Tierra de jardinera",root,new Vector3(11.2f,.405f,1.3f),new Vector3(.68f,.015f,6.8f),Q.Earth,false);
            for(int i=0;i<7;i++) Shape(PrimitiveType.Sphere,"Arbusto de jardinera",root,new Vector3(11.15f,.75f,-1.6f+i*.9f),new Vector3(.75f,.8f,.85f),Q.Leaves);
            Q.Tree(root,new Vector3(9.7f,0f,2.8f),4.6f); Q.Tree(root,new Vector3(8.3f,0f,-1.5f),3.8f);
            foreach(Vector3 position in new[]{new Vector3(5.7f,0f,-2.7f),new Vector3(6.1f,0f,-1.3f),new Vector3(6.6f,0f,1.7f),new Vector3(7f,0f,3.2f)})
                Box("Paso de concreto en jardín",root,position+Vector3.up*.012f,new Vector3(.85f,.02f,.65f),Q.Concrete,false);
            G.Table("Banca del jardín",root,new Vector3(10.2f,.48f,-2.2f),new Vector2(1.8f,.6f),G.Wood);
            Box("Bodega de servicio",root,new Vector3(10.4f,1.3f,8.5f),new Vector3(2.5f,2.6f,3.4f),Q.Stucco);
            Box("Techo de bodega",root,new Vector3(10.4f,2.68f,8.5f),new Vector3(2.7f,.16f,3.6f),G.Clay);
            Box("Puerta de bodega",root,new Vector3(10.4f,1.05f,6.75f),new Vector3(.95f,2.1f,.12f),G.Teal);
            G.Table("Cubierta de servicio",root,new Vector3(9.3f,.95f,4.5f),new Vector2(2.4f,1.1f),G.White);
            Box("Lavadero de concreto",root,new Vector3(9.5f,.86f,6.0f),new Vector3(1.5f,.28f,1.0f),Q.Concrete);
            foreach(float x in new[]{8.95f,10.05f}) Box("Soporte de lavadero",root,new Vector3(x,.38f,6f),new Vector3(.18f,.76f,.7f),Q.Concrete);
            Box("Pileta",root,new Vector3(9.85f,1.008f,6f),new Vector3(.55f,.016f,.7f),G.Dark,false);
            for(int i=0;i<7;i++) Box("Estría de lavadero",root,new Vector3(9.12f,1.015f,5.65f+i*.11f),new Vector3(.5f,.025f,.035f),G.White,false);
            Q.Beam("Tubo expuesto",root,new Vector3(10.4f,.1f,6.4f),new Vector3(10.4f,1.35f,6.4f),.045f,G.White);
            Q.Beam("Grifo de lavadero",root,new Vector3(10.4f,1.35f,6.4f),new Vector3(10.0f,1.35f,6.4f),.045f,G.Steel);
            Q.Pot(root,new Vector3(11.1f,0f,5.7f));
        }
    }
}
