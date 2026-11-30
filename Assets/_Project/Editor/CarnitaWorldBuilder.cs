using UnityEngine;
using UnityEngine.Rendering;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.CarnitaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class CarnitaWorldBuilder
    {
        internal static void Create()
        {
            Transform root = Group("Patio de Toño · La carnita");
            Shell(root); MainPatio(Group("Patio principal", root));
            GrillArea(Group("Zona del asador", root));
            CoveredArea(Group("Área techada", root));
            ServiceArea(Group("Zona de servicio", root));
            Party(Group("Fiesta que se salió de control", root));
            foreach (Light light in Object.FindObjectsByType<Light>())
            {
                if (light.type != LightType.Directional) { light.enabled = false; continue; }
                light.name = "Sol provisional de tarde"; light.transform.rotation = Quaternion.Euler(52f, -32f, 0f);
                light.color = new Color(1f, 0.89f, 0.70f); light.intensity = 1.8f;
                light.shadows = LightShadows.Soft; RenderSettings.sun = light;
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.63f, 0.76f, 0.87f);
            RenderSettings.ambientEquatorColor = new Color(0.58f, 0.53f, 0.43f);
            RenderSettings.ambientGroundColor = new Color(0.32f, 0.25f, 0.18f);
            RenderSettings.fog = false;
        }

        private static void Shell(Transform root)
        {
            Box("Piso continuo del patio", root, new Vector3(0f, -0.15f, 0.5f), new Vector3(13.6f, 0.3f, 12f), G.Sand);
            for (int x = 0; x < 17; x++)
                Box("Junta de piso vertical", root, new Vector3(-6.4f + x * 0.8f, 0.002f, 0.5f), new Vector3(0.015f, 0.003f, 11.9f), G.Clay, false);
            for (int z = 0; z < 15; z++)
                Box("Junta de piso horizontal", root, new Vector3(0f, 0.002f, -5.1f + z * 0.8f), new Vector3(13.5f, 0.003f, 0.015f), G.Clay, false);
            Box("Barda del fondo", root, new Vector3(0f, 1.55f, 6.5f), new Vector3(13.6f, 3.1f, 0.20f), G.Cream);
            foreach (float x in new[] { -6.8f, 6.8f })
            {
                Box("Barda lateral", root, new Vector3(x, 1.35f, 0.5f), new Vector3(0.20f, 2.7f, 12f), G.Cream);
                Box("Zócalo de ladrillo", root, new Vector3(x > 0 ? 6.68f : -6.68f, 0.22f, 0.5f), new Vector3(0.035f, 0.44f, 11.9f), G.Clay, false);
            }
            Box("Barda de entrada", root, new Vector3(0f, 1.35f, -5.5f), new Vector3(13.6f, 2.7f, 0.2f), G.Clay);
            Box("Portón de entrada", root, new Vector3(0f, 1.15f, -5.37f), new Vector3(2.3f, 2.3f, 0.10f), G.Teal);
            for (int i = -4; i <= 4; i++)
                Box("Tablilla del portón", root, new Vector3(i * 0.24f, 1.15f, -5.30f), new Vector3(0.04f, 2.2f, 0.035f), G.Dark, false);
            G.Table("Banco de entrada", root, new Vector3(-5f, 0.48f, -4.4f), new Vector2(1.8f, 0.6f), G.Wood);
            G.Sign(root, "PATIO DE TOÑO\nNO VOLVER A INVITAR A LOS PRIMOS", new Vector3(.3f, 2.1f, 6.35f), new Vector2(3.4f, 0.9f));
        }

        private static void MainPatio(Transform root)
        {
            G.Table("Mesa de la carnita", root, new Vector3(-3f, 0.83f, -0.4f), new Vector2(2.5f, 1.5f), G.White);
            Box("Camino de mesa coral", root, new Vector3(-3f, 0.883f, -0.4f), new Vector3(0.55f, 0.005f, 1.47f), G.Red, false);
            G.Cooler(root, new Vector3(-5.3f, 0f, -0.9f), G.Blue);
            Cylinder("Bote de aluminio", root, new Vector3(-5.9f, 0.36f, -2.7f), new Vector3(0.55f, 0.36f, 0.55f), G.Steel, true);
            Cylinder("Boca del bote", root, new Vector3(-5.9f, 0.727f, -2.7f), new Vector3(0.49f, 0.007f, 0.49f), G.Dark);
            G.Sign(root, "ÉRAMOS SEIS\n¿POR QUÉ HAY 40 PLATOS?", new Vector3(-3f, 1.85f, 6.35f), new Vector2(2.5f, 0.85f));
        }

        private static void GrillArea(Transform root)
        {
            Box("Asador de ladrillo", root, new Vector3(4.7f, 0.46f, -0.3f), new Vector3(2.1f, 0.92f, 1.05f), G.Clay);
            Box("Hueco del carbón", root, new Vector3(4.7f, 0.96f, -0.3f), new Vector3(1.95f, 0.1f, 0.94f), G.Dark);
            for (int i = 0; i < 9; i++)
            {
                Box("Varilla de parrilla", root, new Vector3(3.82f + i * 0.22f, 1.035f, -0.3f), new Vector3(0.035f, 0.035f, 0.94f), G.Steel, false);
                Shape(PrimitiveType.Sphere, "Carbón apagado", root, new Vector3(3.9f + i * 0.19f, 1.004f, -0.2f + i % 2 * 0.15f), new Vector3(0.18f, 0.1f, 0.16f), G.Dark);
            }
            Box("Borde frontal del asador", root, new Vector3(4.7f, 1f, -0.85f), new Vector3(2.2f, 0.12f, 0.14f), G.Clay);
            G.Table("Mesa de preparación", root, new Vector3(4.7f, 0.98f, 1.7f), new Vector2(2.2f, 0.85f), G.Steel);
            Box("Tabla de picar", root, new Vector3(4f, 1.036f, 1.65f), new Vector3(0.5f, 0.012f, 0.48f), G.Wood, false);
            Cylinder("Tanque desconectado", root, new Vector3(6.05f, 0.45f, 0.65f), new Vector3(0.44f, 0.45f, 0.44f), G.White, true);
            Box("Válvula cerrada", root, new Vector3(6.05f, 0.96f, 0.65f), new Vector3(0.16f, 0.12f, 0.13f), G.Red, false);
        }

        private static void CoveredArea(Transform root)
        {
            Box("Techo de lámina terracota", root, new Vector3(-3.35f, 3.35f, 4.4f), new Vector3(6f, 0.16f, 3.8f), G.Clay);
            foreach (float x in new[] { -6.2f, -0.5f })
            foreach (float z in new[] { 2.6f, 6.1f })
                Box("Pilar de la terraza", root, new Vector3(x, 1.65f, z), new Vector3(0.14f, 3.3f, 0.14f), G.Teal);
            for (int i = 0; i < 14; i++)
                Box("Costilla de lámina", root, new Vector3(-6.1f + i * 0.42f, 3.45f, 4.4f), new Vector3(0.055f, 0.07f, 3.8f), G.Clay, false);
            G.Table("Mesa de bebidas", root, new Vector3(-2.8f, 0.83f, 4.1f), new Vector2(3.2f, 1.1f), G.Teal);
            G.Cooler(root, new Vector3(-5.6f, 0f, 4.8f), G.Red);
            foreach (Vector3 position in new[] { new Vector3(-5.7f, 0.24f, 5.85f), new Vector3(-4.95f, 0.24f, 5.85f) })
            {
                Box("Caja de provisiones", root, position, new Vector3(0.62f, 0.48f, 0.55f), G.Wood);
                Box("Cinta de caja", root, position + Vector3.up * 0.246f, new Vector3(0.08f, 0.005f, 0.55f), G.Yellow, false);
            }
            G.Sign(root, "NO ALIMENTAR AL TÍO\nYA MORDIÓ A TRES", new Vector3(-5.45f, 1.75f, 6.35f), new Vector2(2.0f, 0.8f));
        }

        private static void ServiceArea(Transform root)
        {
            Box("Gabinete exterior", root, new Vector3(4.65f, 0.46f, 5.35f), new Vector3(2.9f, 0.92f, 0.9f), G.Teal);
            Box("Cubierta de cocina", root, new Vector3(4.65f, 0.96f, 5.35f), new Vector3(3f, 0.08f, 1f), G.White);
            Box("Fregadero exterior", root, new Vector3(5.55f, 1.005f, 5.35f), new Vector3(0.75f, 0.015f, 0.65f), G.Steel, false);
            Box("Interior del fregadero", root, new Vector3(5.55f, 1.015f, 5.35f), new Vector3(0.59f, 0.008f, 0.49f), G.Dark, false);
            Cylinder("Grifo del patio", root, new Vector3(5.55f, 1.22f, 5.72f), new Vector3(0.05f, 0.21f, 0.05f), G.Steel);
            Box("Salida del grifo", root, new Vector3(5.55f, 1.40f, 5.6f), new Vector3(0.05f, 0.05f, 0.29f), G.Steel, false);
            Box("Alacena de servicio", root, new Vector3(6.05f, 1.1f, 3.75f), new Vector3(0.8f, 2.2f, 0.65f), G.Wood);
            for (int i = 0; i < 4; i++)
                Box("Frente de gabinete", root, new Vector3(3.55f + i * 0.72f, 0.51f, 4.885f), new Vector3(0.66f, 0.7f, 0.025f), G.Cream, false);
            G.Sign(root, "SERVICIO\nLAS PINZAS NO SON BASURA", new Vector3(4.7f, 2.15f, 6.35f), new Vector2(2.8f, 0.85f));
        }

        private static void Party(Transform root)
        {
            Material pink = G.Paint("InflableRosa", new Color(0.96f, 0.28f, 0.46f));
            Transform inflatable = Group("Inflable de los primos", root); inflatable.localPosition = Vector3.left * .3f;
            for (int i = 0; i < 14; i++)
            {
                float angle = i * Mathf.PI * 2f / 14f;
                Shape(PrimitiveType.Sphere, "Aro del inflable", inflatable, new Vector3(-5.45f + Mathf.Cos(angle) * 0.52f, 0.36f, 1.25f + Mathf.Sin(angle) * 0.52f), new Vector3(0.4f, 0.32f, 0.4f), pink);
            }
            Box("Huella del inflable", inflatable, new Vector3(-5.45f, 0.16f, 1.25f), new Vector3(1.35f, 0.3f, 1.35f), pink).GetComponent<Renderer>().enabled = false;
            Cylinder("Cuello del flamingo", inflatable, new Vector3(-5.45f, 0.94f, 1.76f), new Vector3(0.19f, 0.55f, 0.19f), pink);
            Shape(PrimitiveType.Sphere, "Cabeza del flamingo", inflatable, new Vector3(-5.45f, 1.5f, 1.76f), new Vector3(0.43f, 0.38f, 0.35f), pink);
            Shape(PrimitiveType.Sphere, "Pico del flamingo", inflatable, new Vector3(-5.45f, 1.44f, 1.47f), new Vector3(0.16f, 0.2f, 0.38f), G.Dark);
            foreach (float x in new[] { -5.65f, -5.25f })
                Shape(PrimitiveType.Sphere, "Ojo absurdo", inflatable, new Vector3(x, 1.54f, 1.69f), Vector3.one * 0.07f, G.White);
            Material[] colors = { G.Red, G.Yellow, G.Teal, pink, G.Blue };
            foreach (float z in new[] { -2.6f, 1.8f, 5.7f })
            {
                Box("Cuerda de papel picado", root, new Vector3(0f, 2.8f, z), new Vector3(13.3f, 0.015f, 0.015f), G.Wood, false);
                for (int i = 0; i < 18; i++)
                {
                    Transform flag = Group("Papel picado", root); flag.localPosition = new Vector3(-6.2f + i * 0.73f, 2.58f, z);
                    Box("Papel de color", flag, Vector3.zero, new Vector3(0.48f, 0.38f, 0.012f), colors[i % colors.Length], false);
                    for (int cut = -1; cut <= 1; cut++)
                        Box("Recorte marfil", flag, new Vector3(cut * 0.13f, 0f, -0.009f), new Vector3(0.055f, 0.08f, 0.004f), G.Cream, false);
                }
            }
            for (int i = 0; i < 7; i++)
                Cylinder("Torre absurda de platos", root, new Vector3(-5.5f, 0.67f + i * 0.025f, 4.8f), new Vector3(0.36f, 0.01f, 0.36f), G.White);
        }
    }
}
