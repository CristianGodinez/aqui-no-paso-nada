using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class PartySetDressingBuilder
    {
        internal static void Create(Transform apartment)
        {
            Transform root = Group("Vida de estudiante · ambientación", apartment);
            BannerAndGarland(root);
            StudentProps(root);
            KitchenProps(root);
            Lighting(root);
        }

        private static void BannerAndGarland(Transform root)
        {
            Box("Letrero de la reunión", root, new Vector3(-2.55f, 2.25f, 4.68f), new Vector3(2.3f, 0.62f, 0.03f), White, false);
            Label("Pretexto de la fiesta", root, "ERA GRUPO DE ESTUDIO", new Vector3(-2.55f, 2.25f, 4.656f),
                new Vector2(2.12f, 0.49f), 1.7f, new Color(0.35f, 0.12f, 0.07f));

        }

        private static void StudentProps(Transform root)
        {
            Material leaf = Material("HojaVerde", new Color(0.18f, 0.32f, 0.12f));
            Cylinder("Maceta de barro", root, new Vector3(-4.02f, 0.2f, 4.12f), new Vector3(0.36f, 0.2f, 0.36f), Coral, true);
            Cylinder("Tallo de planta", root, new Vector3(-4.02f, 0.72f, 4.12f), new Vector3(0.035f, 0.4f, 0.035f), Wood);
            for (int index = 0; index < 5; index++)
            {
                float angle = index * Mathf.PI * 0.4f;
                GameObject part = Shape(PrimitiveType.Sphere, "Hoja estilizada", root,
                    new Vector3(-4.02f + Mathf.Cos(angle) * 0.18f, 0.77f + index * 0.07f, 4.12f + Mathf.Sin(angle) * 0.18f),
                    new Vector3(0.4f, 0.11f, 0.16f), leaf);
                part.transform.localRotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 25f);
            }
            Material blue = Material("LibrosAzul", new Color(0.18f, 0.32f, 0.47f));
            for (int index = 0; index < 4; index++)
            {
                Box("Libro de la carrera", root, new Vector3(-3.75f, 0.80f + index * 0.04f, -2.67f),
                    new Vector3(0.31f, 0.035f, 0.4f), index % 2 == 0 ? blue : Coral, false);
                Box("Libro en mueble", root, new Vector3(-3.35f + index * 0.13f, 0.37f, 3.81f),
                    new Vector3(0.09f, 0.25f, 0.23f), index % 2 == 0 ? blue : White, false);
            }
            Box("Marco de foto", root, new Vector3(3.65f, 1.6f, -4.26f), new Vector3(1f, 0.65f, 0.035f), Teal, false);
            Label("Bienvenida", root, "DEPTO. 302\nPROHIBIDO MADRUGAR", new Vector3(3.65f, 1.6f, -4.23f),
                new Vector2(0.87f, 0.52f), 1f, Color.white, new Vector3(0f, 180f, 0f));
            Box("Llaves en recibidor", root, new Vector3(3.45f, 0.78f, -3.77f), new Vector3(0.18f, 0.015f, 0.08f), Metal, false);
            Box("Carta pendiente", root, new Vector3(3.9f, 0.78f, -3.77f), new Vector3(0.24f, 0.01f, 0.17f), White, false);
            Label("Aviso de renta", root, "RENTA", new Vector3(3.9f, 0.79f, -3.77f), new Vector2(0.22f, 0.12f), 0.65f,
                new Color(0.3f, 0.1f, 0.05f), new Vector3(90f, 0f, 0f));
        }

        private static void KitchenProps(Transform root)
        {
            for (int index = 0; index < 3; index++)
                Cylinder("Plato apilado", root, new Vector3(2.95f, 1.04f + index * 0.025f, 4.27f), new Vector3(0.29f, 0.012f, 0.29f), White);
            Box("Pizarrón del refri", root, new Vector3(3.88f, 1.77f, 0.874f), new Vector3(0.65f, 0.36f, 0.012f), Teal, false);
            Label("Habitante del congelador", root, "NO ABRIR\nYA PAGA RENTA", new Vector3(3.88f, 1.77f, 0.862f),
                new Vector2(0.6f, 0.31f), 0.9f, Color.white);
            Shape(PrimitiveType.Sphere, "Imán rojo", root, new Vector3(3.63f, 1.98f, 0.86f), Vector3.one * 0.055f, Coral);
            Box("Chancla perdida suela", root, new Vector3(3.84f, 2.12f, 1.2f), new Vector3(0.23f, 0.035f, 0.39f), Dark, false);
            Box("Chancla perdida tira", root, new Vector3(3.84f, 2.18f, 1.17f), new Vector3(0.24f, 0.085f, 0.13f), Coral, false);
            Box("Trapo doblado", root, new Vector3(2.76f, 1.04f, 3.97f), new Vector3(0.3f, 0.02f, 0.18f), Teal, false);
            Cylinder("Lámpara comedor pantalla", root, new Vector3(2.35f, 2.57f, 0.05f), new Vector3(0.48f, 0.13f, 0.48f), White);
            Cylinder("Cable lámpara comedor", root, new Vector3(2.35f, 2.85f, 0.05f), new Vector3(0.014f, 0.16f, 0.014f), Dark);
        }

        private static void Lighting(Transform root)
        {
            foreach (Light light in Object.FindObjectsByType<Light>())
                if (light.type == LightType.Directional)
                {
                    light.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
                    light.intensity = 1.05f;
                    light.color = new Color(1f, 0.93f, 0.81f);
                    light.shadowStrength = 0.48f;
                }
            foreach (Vector3 position in new[] { new Vector3(-2f, 2.55f, 1.3f), new Vector3(2.4f, 2.55f, 2f) })
            {
                Transform lamp = Group("Luz provisional de ambiente", root);
                lamp.localPosition = position;
                Light light = lamp.gameObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 8f;
                light.intensity = 2.8f;
                light.color = new Color(1f, 0.86f, 0.67f);
                light.shadows = LightShadows.None;
            }
        }
    }
}
