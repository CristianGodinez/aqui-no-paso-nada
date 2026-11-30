using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Tools;
using UnityEditor;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.CarnitaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class CarnitaObjectivesBuilder
    {
        internal static TrashPickup[] Trash(TrashCounter counter)
        {
            Vector3[] positions =
            {
                new Vector3(-3.8f,.89f,-.4f), new Vector3(-2.2f,.89f,-.65f), new Vector3(-3.2f,.89f,.05f), new Vector3(-2.6f,.89f,-.25f),
                new Vector3(-4.4f,.02f,-2f), new Vector3(-1.2f,.02f,-2.4f), new Vector3(-4.8f,.02f,.6f), new Vector3(-2.7f,.02f,1.7f),
                new Vector3(4.2f,1.06f,-.1f), new Vector3(5.2f,1.06f,-.25f), new Vector3(3.3f,.02f,-1.9f), new Vector3(5.9f,.02f,-1.6f),
                new Vector3(2.6f,.02f,.4f), new Vector3(4f,1.05f,1.7f), new Vector3(5.5f,1.05f,1.7f),
                new Vector3(-4f,.89f,4f), new Vector3(-2.8f,.89f,4.3f), new Vector3(-1.5f,.89f,4.1f), new Vector3(-5.8f,.64f,4.6f),
                new Vector3(-4.7f,.02f,3.5f), new Vector3(-.9f,.02f,4.8f), new Vector3(-3.2f,.02f,5.6f),
                new Vector3(3.6f,1.01f,5.4f), new Vector3(4.2f,1.01f,5.1f), new Vector3(5.9f,.02f,4.8f),
                new Vector3(2.7f,.02f,4f), new Vector3(3.5f,.02f,2.9f), new Vector3(.8f,.02f,2.4f)
            };
            int[] kinds = { 0,1,2,3,4,0,1,3,4,3,1,4,0,2,3,0,2,3,1,4,2,0,3,4,1,0,2,4 };
            string[] names = { "botella", "lata", "lata", "plato", "restos de comida" };
            Transform root = Group("28 residuos · por actividad de la fiesta");
            var items = new TrashPickup[28];
            for (int i = 0; i < items.Length; i++)
            {
                Transform item = Group($"Residuo {i + 1:00} · {names[kinds[i]]}", root); item.gameObject.SetActive(false);
                item.position = positions[i]; item.rotation = Quaternion.Euler(0f, i * 29 % 80 - 40, 0f);
                Vector3 size = CarnitaPropBuilder.Trash(item, kinds[i]);
                BoxCollider collider = item.gameObject.AddComponent<BoxCollider>(); collider.size = size; collider.center = Vector3.up * size.y * .5f;
                items[i] = item.gameObject.AddComponent<TrashPickup>(); items[i].Configure(counter, names[kinds[i]]);
                item.gameObject.SetActive(true);
            }
            return items;
        }

        internal static CleanableStain[] Stains()
        {
            Vector3[] positions =
            {
                new Vector3(-3.5f,.889f,-.5f), new Vector3(-2.35f,.889f,-.4f), new Vector3(4.5f,1.06f,-.3f),
                new Vector3(4.8f,1.04f,1.7f), new Vector3(-2.4f,.889f,4.1f), new Vector3(3.9f,1.006f,5.35f),
                new Vector3(-3f,.016f,-2.7f), new Vector3(-4.15f,.016f,1.15f), new Vector3(3.5f,.016f,-2.3f),
                new Vector3(2.6f,.016f,1.5f), new Vector3(-1.3f,.016f,3f), new Vector3(3f,.016f,4.6f)
            };
            Vector2[] sizes = { new Vector2(.85f,.6f), new Vector2(.75f,.7f), new Vector2(1f,.65f), new Vector2(.85f,.65f),
                new Vector2(1f,.7f), new Vector2(.8f,.65f), new Vector2(1.15f,.9f), new Vector2(1.1f,.9f),
                new Vector2(1.15f,1.05f), new Vector2(1.1f,.95f), new Vector2(1.2f,1.05f), new Vector2(1.1f,.95f) };
            string[] labels = { "Salsa de mesa", "Adobo de platos", "Grasa del asador", "Marinada", "Bebida derramada", "Salsa de preparación",
                "Bebida en el patio", "Huella junto al inflable", "Grasa del suelo", "Salsa junto al asador", "Derrame de terraza", "Agua de servicio" };
            var items = new CleanableStain[12]; Transform root = Group("12 manchas · seis superficies y seis suelos");
            for (int i = 0; i < items.Length; i++)
            {
                bool floor = i >= 6;
                Material material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Cleaning/" + (floor ? "ManchaSuelo" : "ManchaMesa") + ".mat");
                items[i] = CleaningSceneGenerator.CreateStain($"carnita-mancha-{i + 1:00}", floor ? StainSurface.Floor : StainSurface.Furniture,
                    floor ? ToolKind.Mop : ToolKind.Sponge, positions[i], sizes[i], material, i + 20);
                items[i].name = labels[i] + (floor ? " · Trapeador" : " · Esponja"); items[i].transform.SetParent(root, true);
            }
            return items;
        }

        internal static CarryableFurniture[] Chairs(FurnitureCarryController carrier)
        {
            Vector3[] starts = { new Vector3(-4.9f,0f,-3.15f), new Vector3(-.8f,0f,.9f), new Vector3(3f,0f,-2.8f), new Vector3(4.1f,0f,2.7f) };
            Vector3[] targets = { new Vector3(-3.8f,0f,-1.78f), new Vector3(-2.3f,0f,1.05f), new Vector3(-4f,0f,2.85f), new Vector3(-2.25f,0f,2.85f) };
            var items = new CarryableFurniture[4]; Transform root = Group("4 sillas de plástico y sus destinos");
            Material marker = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/MissionH3/DestinoSillas.mat");
            if (marker == null) marker = G.Paint("DestinoSilla", new Color(.18f,.8f,.53f));
            for (int i = 0; i < 4; i++)
            {
                GameObject destination = G.Chair("Silueta silla " + (i + 1), marker, false);
                destination.transform.SetParent(root, false); destination.transform.SetPositionAndRotation(targets[i], Quaternion.Euler(0f, i == 1 ? 180f : 0f, 0f)); destination.SetActive(false);
                GameObject chair = G.Chair("Silla de plástico " + (i + 1), i % 2 == 0 ? G.White : G.Red, true);
                chair.SetActive(false); chair.transform.SetParent(root, false); chair.transform.SetPositionAndRotation(starts[i], Quaternion.Euler(0f, i * 47f - 20f, 0f));
                items[i] = chair.AddComponent<CarryableFurniture>(); items[i].Configure("carnita-silla-" + (i + 1), carrier, destination.transform, destination);
                chair.SetActive(true);
            }
            return items;
        }

        internal static void Bonuses(BonusObjectives tracker)
        {
            Vector3[] positions = { new Vector3(-5f,.535f,-4.4f), new Vector3(-1.7f,.89f,4.35f), new Vector3(-5.3f,.64f,-.9f),
                new Vector3(5.4f,1.04f,1.65f), new Vector3(4.7f,1.005f,5.4f) };
            string[] titles = { "Llaves del automóvil", "Celular de Toño", "Cartera", "Pinzas del asador", "Bocina portátil" };
            var items = new BonusPickup[5];
            for (int i = 0; i < items.Length; i++)
            {
                Transform item = Group("Extra · " + titles[i], tracker.transform); item.position = positions[i];
                Vector3 size = CarnitaPropBuilder.PersonalItem(item, i);
                BoxCollider collider = item.gameObject.AddComponent<BoxCollider>(); collider.size = size; collider.center = Vector3.up * size.y * .5f;
                items[i] = item.gameObject.AddComponent<BonusPickup>(); items[i].Configure("extra-" + (i + 1), titles[i], tracker);
            }
            tracker.name = "Objetos personales de Toño"; tracker.Configure(items); tracker.gameObject.SetActive(false);
        }
    }
}
