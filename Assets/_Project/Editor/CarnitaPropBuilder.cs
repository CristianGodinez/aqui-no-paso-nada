using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.CarnitaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class CarnitaPropBuilder
    {
        internal static Vector3 Trash(Transform root, int kind)
        {
            switch (kind)
            {
                case 0:
                    LaDesveladaInstaller.AddVisual(root);
                    return new Vector3(.15f,.45f,.15f);
                case 1:
                    LataMeshyInstaller.AddVisual(root);
                    return new Vector3(0.18f, 0.26f, 0.18f);
                case 2:
                    LataMeshyInstaller.AddVisual(root);
                    return new Vector3(0.21f, 0.25f, 0.21f);
                case 3:
                    Cylinder("Plato desechable", root, new Vector3(0f, 0.015f, 0f), new Vector3(0.35f, 0.015f, 0.35f), G.White);
                    Cylinder("Salsa del plato", root, new Vector3(0f, 0.032f, 0f), new Vector3(0.23f, 0.002f, 0.23f), G.Red);
                    Box("Tenedor desechable", root, new Vector3(0.08f, 0.04f, 0.03f), new Vector3(0.025f, 0.012f, 0.22f), G.White, false);
                    return new Vector3(0.38f, 0.08f, 0.38f);
                default:
                    Cylinder("Tortilla abandonada", root, new Vector3(0f, 0.01f, 0f), new Vector3(0.28f, 0.01f, 0.25f), G.Cream);
                    Shape(PrimitiveType.Capsule, "Carne quemada", root, new Vector3(0f, 0.05f, 0f), new Vector3(0.10f, 0.10f, 0.16f), G.Wood);
                    Shape(PrimitiveType.Sphere, "Limón exprimido", root, new Vector3(0.12f, 0.055f, 0.04f), new Vector3(0.09f, 0.07f, 0.09f), G.Teal);
                    return new Vector3(0.34f, 0.16f, 0.3f);
            }
        }

        internal static Vector3 PersonalItem(Transform root, int index)
        {
            if (index == 0)
            {
                Cylinder("Llavero", root, new Vector3(-0.06f, 0.025f, 0f), new Vector3(0.09f, 0.01f, 0.09f), G.Yellow);
                foreach (float z in new[] { -0.03f, 0.04f })
                {
                    Box("Llave de auto", root, new Vector3(0.04f, 0.027f, z), new Vector3(0.18f, 0.018f, 0.025f), G.Steel, false);
                    Box("Diente de llave", root, new Vector3(0.11f, 0.033f, z + 0.015f), new Vector3(0.025f, 0.018f, 0.04f), G.Steel, false);
                }
            }
            else if (index == 1)
            {
                Box("Celular perdido", root, new Vector3(0f, 0.03f, 0f), new Vector3(0.14f, 0.06f, 0.26f), G.Dark, false);
                Box("Pantalla de celular", root, new Vector3(0f, 0.063f, 0f), new Vector3(0.12f, 0.005f, 0.22f), G.Blue, false);
            }
            else if (index == 2)
            {
                Box("Cartera de Toño", root, new Vector3(0f, 0.035f, 0f), new Vector3(0.25f, 0.07f, 0.19f), G.Wood, false);
                Box("Costura dorada", root, new Vector3(0f, 0.074f, 0f), new Vector3(0.23f, 0.008f, 0.025f), G.Yellow, false);
            }
            else if (index == 3)
            {
                foreach (float x in new[] { -0.045f, 0.045f })
                {
                    Box("Brazo de pinzas", root, new Vector3(x, 0.025f, 0f), new Vector3(0.025f, 0.03f, 0.36f), G.Steel, false);
                    Box("Mango de pinzas", root, new Vector3(x, 0.025f, 0.08f), new Vector3(0.035f, 0.035f, 0.17f), G.Red, false);
                    Box("Punta de pinzas", root, new Vector3(x, 0.025f, -0.18f), new Vector3(0.07f, 0.03f, 0.09f), G.Steel, false);
                }
            }
            else
            {
                Box("Bocina portátil", root, new Vector3(0f, 0.14f, 0f), new Vector3(0.4f, 0.28f, 0.2f), G.Dark, false);
                foreach (float x in new[] { -0.11f, 0.11f })
                {
                    GameObject speaker = Cylinder("Altavoz", root, new Vector3(x, 0.14f, -0.106f), new Vector3(0.15f, 0.008f, 0.15f), G.Steel);
                    speaker.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                }
                Box("Asa de bocina", root, new Vector3(0f, 0.32f, 0f), new Vector3(0.26f, 0.045f, 0.05f), G.Yellow, false);
            }
            Label("Distintivo de objeto personal", root, "EXTRA", new Vector3(0f, 0.4f, 0f), new Vector2(0.5f, 0.14f), 0.65f, new Color(1f, 0.8f, 0.2f));
            return index == 4 ? new Vector3(0.45f, 0.37f, 0.27f) : new Vector3(0.28f, 0.10f, 0.42f);
        }
    }
}
