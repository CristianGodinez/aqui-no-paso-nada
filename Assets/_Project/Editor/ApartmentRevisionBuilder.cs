using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class ApartmentRevisionBuilder
    {
        internal static Transform Create()
        {
            Transform root = Group("Departamento revisado · Hito 3.5");
            Shell(root);
            LivingRoom(root);
            Kitchen(root);
            Entry(root);
            return root;
        }

        private static void Shell(Transform root)
        {
            Material floor = Material("LosetaArena", new Color(0.63f, 0.49f, 0.33f));
            Material grout = Material("JuntaLoseta", new Color(0.34f, 0.30f, 0.23f));
            Box("Piso continuo", root, new Vector3(0f, -0.15f, 0.2f), new Vector3(8.8f, 0.3f, 9.2f), floor);
            for (int index = 0; index < 15; index++)
            {
                Box("Junta horizontal", root, new Vector3(0f, 0.001f, -4.1f + index * 0.63f), new Vector3(8.7f, 0.002f, 0.012f), grout, false);
                if (index < 14) Box("Junta vertical", root, new Vector3(-4.1f + index * 0.63f, 0.001f, 0.2f), new Vector3(0.012f, 0.002f, 9.1f), grout, false);
            }
            Wall(root, "Pared fondo", new Vector3(0f, 0f, 4.8f), new Vector3(8.8f, 0f, 0.16f));
            Wall(root, "Pared entrada", new Vector3(0f, 0f, -4.4f), new Vector3(8.8f, 0f, 0.16f));
            Wall(root, "Pared sala", new Vector3(-4.4f, 0f, 0.2f), new Vector3(0.16f, 0f, 9.2f));
            Wall(root, "Pared cocina", new Vector3(4.4f, 0f, 0.2f), new Vector3(0.16f, 0f, 9.2f));
            GameObject ceiling = Box("Techo provisional", root, new Vector3(0f, 3.06f, 0.2f), new Vector3(8.8f, 0.12f, 9.2f), White);
            ceiling.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Box("Zoclo posterior", root, new Vector3(0f, 0.07f, 4.69f), new Vector3(8.7f, 0.14f, 0.04f), Wood, false);
            Box("Zoclo lateral", root, new Vector3(-4.29f, 0.07f, 0.2f), new Vector3(0.04f, 0.14f, 9.1f), Wood, false);
            Material tile = Material("AzulejoSalvia", new Color(0.46f, 0.57f, 0.47f));
            for (int x = 0; x < 5; x++)
            for (int z = 0; z < 5; z++)
                Box("Loseta cocina", root, new Vector3(1.62f + x * 0.54f, 0.004f, 2.05f + z * 0.54f),
                    new Vector3(0.52f, 0.006f, 0.52f), (x + z) % 2 == 0 ? tile : White, false);
        }

        private static void Wall(Transform root, string name, Vector3 position, Vector3 footprint)
        {
            Box(name, root, position + Vector3.up * 1.5f, new Vector3(footprint.x, 3f, footprint.z), Cream);
            bool horizontal = footprint.x > footprint.z;
            Vector3 face = horizontal ? new Vector3(0f, 0f, position.z > 0 ? -0.09f : 0.09f) :
                new Vector3(position.x > 0 ? -0.09f : 0.09f, 0f, 0f);
            Box(name + " · lambrín", root, position + face + Vector3.up * 0.47f,
                new Vector3(horizontal ? footprint.x : 0.018f, 0.94f, horizontal ? 0.018f : footprint.z), Teal, false);
            Box(name + " · cenefa", root, position + face * 1.05f + Vector3.up * 0.98f,
                new Vector3(horizontal ? footprint.x : 0.025f, 0.035f, horizontal ? 0.025f : footprint.z), Wood, false);
        }

        private static void LivingRoom(Transform root)
        {
            Transform living = Group("Sala · reunión y televisión", root);
            Material upholstery = Material("TapizOliva", new Color(0.31f, 0.40f, 0.23f));
            Material cushion = Material("CojinMostaza", new Color(0.74f, 0.51f, 0.18f));
            Box("Sofá base", living, new Vector3(-3.75f, 0.25f, 1.8f), new Vector3(1.1f, 0.38f, 3.1f), upholstery);
            Box("Sofá respaldo", living, new Vector3(-4.1f, 0.76f, 1.8f), new Vector3(0.28f, 0.96f, 3.15f), upholstery);
            foreach (float z in new[] { 0.8f, 1.8f, 2.8f })
            {
                Box("Cojín de asiento", living, new Vector3(-3.65f, 0.49f, z), new Vector3(0.83f, 0.1f, 0.94f), upholstery);
                Box("Cojín de respaldo", living, new Vector3(-3.94f, 0.83f, z), new Vector3(0.21f, 0.63f, 0.86f), upholstery, false);
            }
            foreach (float z in new[] { 0.18f, 3.42f })
                Box("Sofá brazo", living, new Vector3(-3.7f, 0.59f, z), new Vector3(1.08f, 0.36f, 0.17f), upholstery);
            GameObject pillow = Box("Cojín torcido", living, new Vector3(-3.53f, 0.7f, 0.65f), new Vector3(0.22f, 0.38f, 0.47f), cushion, false);
            pillow.transform.localRotation = Quaternion.Euler(18f, 0f, -12f);
            Box("Tapete tejido", living, new Vector3(-2.5f, 0.007f, 1.9f), new Vector3(3f, 0.012f, 3.5f), Teal, false);
            foreach (float z in new[] { 0.27f, 0.37f, 3.43f, 3.53f })
                Box("Borde del tapete", living, new Vector3(-2.5f, 0.015f, z), new Vector3(2.88f, 0.002f, 0.045f), cushion, false);
            Table("Mesa de centro", living, new Vector3(-2.15f, 0.58f, 1.9f), new Vector3(1.35f, 0.1f, 1f));
            Box("Mueble de televisión", living, new Vector3(-2.65f, 0.35f, 4.12f), new Vector3(2.2f, 0.65f, 0.55f), Wood);
            Box("Hueco del mueble", living, new Vector3(-2.65f, 0.36f, 3.835f), new Vector3(1.96f, 0.3f, 0.02f), Dark, false);
            Box("Televisor marco", living, new Vector3(-2.65f, 1.25f, 4.34f), new Vector3(1.7f, 0.95f, 0.08f), Dark);
            Box("Televisor pantalla", living, new Vector3(-2.65f, 1.25f, 4.292f), new Vector3(1.57f, 0.82f, 0.015f), Teal, false);
            Label("Pantalla sin señal", living, "SIN SEÑAL\nNI RECUERDOS", new Vector3(-2.65f, 1.25f, 4.278f), new Vector2(1.4f, 0.7f), 1.3f, Color.white);
            Box("Base de televisor", living, new Vector3(-2.65f, 0.73f, 4.3f), new Vector3(0.45f, 0.09f, 0.22f), Dark, false);
            Box("Ventana sala", living, new Vector3(-4.305f, 1.95f, 1.9f), new Vector3(0.03f, 1.15f, 1.9f), Material("VidrioAzul", new Color(0.48f, 0.67f, 0.71f)), false);
            foreach (float z in new[] { 0.88f, 2.92f })
                Box("Cortina sala", living, new Vector3(-4.14f, 1.85f, z), new Vector3(0.08f, 1.55f, 0.26f), White, false);
            Box("Marco ventana sala", living, new Vector3(-4.26f, 1.95f, 1.9f), new Vector3(0.06f, 1.2f, 0.045f), Wood, false);
            Box("Repisa ventana", living, new Vector3(-4.15f, 1.34f, 1.9f), new Vector3(0.3f, 0.05f, 2.02f), Wood, false);
        }

        private static void Kitchen(Transform root)
        {
            Transform kitchen = Group("Cocina-comedor · comida y bebidas", root);
            Box("Mueble cocina lateral", kitchen, new Vector3(3.84f, 0.49f, 3.25f), new Vector3(0.95f, 0.98f, 2.6f), Teal);
            Box("Cubierta lateral", kitchen, new Vector3(3.84f, 1f, 3.25f), new Vector3(1f, 0.04f, 2.65f), White);
            Box("Mueble cocina fondo", kitchen, new Vector3(2.5f, 0.49f, 4.25f), new Vector3(2f, 0.98f, 0.9f), Teal);
            Box("Cubierta posterior", kitchen, new Vector3(2.5f, 1f, 4.25f), new Vector3(2.04f, 0.04f, 0.95f), White);
            Box("Barra corta", kitchen, new Vector3(1.1f, 0.49f, 3.25f), new Vector3(0.65f, 0.98f, 2.3f), Wood);
            Box("Cubierta barra", kitchen, new Vector3(1.1f, 1f, 3.25f), new Vector3(0.7f, 0.04f, 2.35f), White);
            for (int index = 0; index < 3; index++)
            {
                Box("Frente de cajón", kitchen, new Vector3(3.348f, 0.61f, 2.35f + index * 0.78f), new Vector3(0.015f, 0.54f, 0.72f), Teal, false);
                Box("Tirador lateral", kitchen, new Vector3(3.32f, 0.79f, 2.35f + index * 0.78f), new Vector3(0.035f, 0.035f, 0.23f), Metal, false);
            }
            for (int x = 0; x < 6; x++)
            for (int y = 0; y < 3; y++)
                Box("Azulejo salpicadero", kitchen, new Vector3(1.65f + x * 0.48f, 1.2f + y * 0.2f, 4.696f),
                    new Vector3(0.46f, 0.18f, 0.015f), (x + y) % 3 == 0 ? Teal : White, false);
            Box("Tarja", kitchen, new Vector3(2.15f, 1.026f, 4.23f), new Vector3(0.72f, 0.015f, 0.52f), Metal, false);
            Box("Interior tarja", kitchen, new Vector3(2.15f, 1.036f, 4.23f), new Vector3(0.59f, 0.005f, 0.39f), Dark, false);
            Cylinder("Grifo", kitchen, new Vector3(2.15f, 1.18f, 4.56f), new Vector3(0.045f, 0.16f, 0.045f), Metal);
            Box("Salida grifo", kitchen, new Vector3(2.15f, 1.32f, 4.46f), new Vector3(0.045f, 0.045f, 0.24f), Metal, false);
            Box("Parrilla", kitchen, new Vector3(3.85f, 1.03f, 3.55f), new Vector3(0.75f, 0.02f, 0.7f), Metal, false);
            foreach (float x in new[] { 3.66f, 4.03f })
            foreach (float z in new[] { 3.38f, 3.72f })
                Cylinder("Quemador", kitchen, new Vector3(x, 1.047f, z), new Vector3(0.23f, 0.006f, 0.23f), Dark);
            Box("Refrigerador", kitchen, new Vector3(3.84f, 1.05f, 1.25f), new Vector3(0.95f, 2.1f, 0.72f), White);
            Box("Junta congelador", kitchen, new Vector3(3.84f, 1.46f, 0.882f), new Vector3(0.91f, 0.025f, 0.012f), Metal, false);
            Box("Manija refrigerador", kitchen, new Vector3(3.48f, 1.07f, 0.84f), new Vector3(0.035f, 0.4f, 0.05f), Dark, false);
            Box("Ventana cocina", kitchen, new Vector3(2.45f, 2.02f, 4.695f), new Vector3(1.3f, 0.85f, 0.025f), Material("VidrioAzul", new Color(0.48f, 0.67f, 0.71f)), false);
            Box("Marco ventana cocina", kitchen, new Vector3(2.45f, 2.02f, 4.67f), new Vector3(0.035f, 0.9f, 0.025f), White, false);
            Table("Mesa comedor", kitchen, new Vector3(2.35f, 0.76f, 0.05f), new Vector3(1.45f, 0.1f, 1.05f));
        }

        private static void Entry(Transform root)
        {
            Transform entry = Group("Entrada y rincón de estudio", root);
            Box("Puerta principal", entry, new Vector3(0f, 1.1f, -4.29f), new Vector3(1.25f, 2.2f, 0.08f), Wood);
            foreach (float x in new[] { -0.7f, 0.7f })
                Box("Marco puerta", entry, new Vector3(x, 1.16f, -4.23f), new Vector3(0.1f, 2.32f, 0.12f), Teal, false);
            Box("Dintel puerta", entry, new Vector3(0f, 2.32f, -4.23f), new Vector3(1.5f, 0.1f, 0.12f), Teal, false);
            Shape(PrimitiveType.Sphere, "Pomo puerta", entry, new Vector3(0.45f, 1f, -4.21f), Vector3.one * 0.09f, Metal);
            Box("Filtro de recibidor", entry, new Vector3(-1.35f, 1.2f, -3.5f), new Vector3(0.12f, 2.4f, 1.6f), Cream);
            Box("Consola entrada", entry, new Vector3(3.65f, 0.38f, -3.75f), new Vector3(1.15f, 0.76f, 0.55f), Wood);
            Table("Escritorio improvisado", entry, new Vector3(-3.2f, 0.74f, -2.65f), new Vector3(1.7f, 0.08f, 0.7f));
            Box("Laptop cerrada", entry, new Vector3(-2.95f, 0.80f, -2.65f), new Vector3(0.48f, 0.035f, 0.33f), Dark, false);
            Box("Corcho de pendientes", entry, new Vector3(-3.2f, 1.65f, -4.29f), new Vector3(1.5f, 0.86f, 0.06f), Wood, false);
            Label("Pendientes de estudiante", entry, "RENTA: AYER\nTESIS: ALGÚN DÍA", new Vector3(-3.2f, 1.65f, -4.245f),
                new Vector2(1.3f, 0.7f), 1.5f, Color.white, new Vector3(0f, 180f, 0f));
        }
    }
}
