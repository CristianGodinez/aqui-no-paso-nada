using AquiNoPasoNada.Furniture;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class MissionFurnitureBuilder
    {
        internal static CarryableFurniture[] Create(FurnitureCarryController carrier)
        {
            Material chairMaterial = MissionWorldBuilder.Material("SillasPlastico", new Color(0.8f, 0.2f, 0.13f));
            Material ghost = MissionWorldBuilder.Material("DestinoSillas", new Color(0.2f, 1f, 0.6f, 0.32f), true);
            var items = new CarryableFurniture[2];
            Vector3[] starts = { new Vector3(3.8f, 0f, -1.4f), new Vector3(-3.4f, 0f, -0.8f) };
            Vector3[] destinations = { new Vector3(-1.6f, 0f, 3.2f), new Vector3(2.6f, 0f, 0.8f) };
            for (int index = 0; index < items.Length; index++)
            {
                GameObject marker = Chair("Destino silla " + (index + 1), ghost, false);
                marker.transform.SetPositionAndRotation(destinations[index], Quaternion.Euler(0f, index == 0 ? -90f : 0f, 0f));
                marker.SetActive(false);
                GameObject chair = Chair("Silla desordenada " + (index + 1), chairMaterial, true);
                chair.SetActive(false);
                chair.transform.SetPositionAndRotation(starts[index], Quaternion.Euler(0f, index == 0 ? 37f : -55f, 0f));
                items[index] = chair.AddComponent<CarryableFurniture>();
                items[index].Configure("silla-" + (index + 1), carrier, marker.transform, marker);
                chair.SetActive(true);
            }
            return items;
        }

        private static GameObject Chair(string name, Material material, bool physical)
        {
            var root = new GameObject(name);
            root.layer = physical ? 0 : 2;
            Part(root.transform, "Asiento", new Vector3(0f, 0.46f, 0f), new Vector3(0.65f, 0.12f, 0.65f), material);
            Part(root.transform, "Respaldo", new Vector3(0f, 0.75f, -0.29f), new Vector3(0.65f, 0.6f, 0.12f), material);
            foreach (float x in new[] { -0.25f, 0.25f })
            foreach (float z in new[] { -0.25f, 0.25f })
                Part(root.transform, "Pata", new Vector3(x, 0.22f, z), new Vector3(0.075f, 0.44f, 0.075f), material);
            if (physical)
            {
                BoxCollider collider = root.AddComponent<BoxCollider>();
                collider.center = new Vector3(0f, 0.525f, 0f);
                collider.size = new Vector3(0.72f, 1.05f, 0.72f);
            }
            return root;
        }

        private static void Part(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = MissionWorldBuilder.Box(name, parent, position, scale, material);
            part.layer = parent.gameObject.layer;
            UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
        }

        internal static void CreateFeedback(FurnitureCounter counter)
        {
            var root = new GameObject("Confirmación de mueble");
            root.SetActive(false);
            AudioSource source = root.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = 0.3f;
            ParticleSystem effect = root.AddComponent<ParticleSystem>();
            var main = effect.main;
            main.playOnAwake = false;
            main.startLifetime = 0.4f;
            main.startSize = 0.035f;
            main.startSpeed = 0.3f;
            main.startColor = new Color(0.2f, 1f, 0.6f, 0.8f);
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = effect.emission;
            emission.rateOverTime = 0f;
            root.GetComponent<ParticleSystemRenderer>().sharedMaterial =
                AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Cleaning/Contacto.mat");
            root.AddComponent<FurniturePlacementFeedback>().Configure(counter, source,
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/Prototype/ManchaLimpia.wav"), effect);
            root.SetActive(true);
        }
    }
}
