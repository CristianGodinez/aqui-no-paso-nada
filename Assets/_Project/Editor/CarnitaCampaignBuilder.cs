using System;
using System.Linq;
using AquiNoPasoNada.Campaign;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class CarnitaCampaignBuilder
    {
        internal static void Install()
        {
            CampaignCatalog catalog = CampaignAssetsBuilder.Create();
            ContractDefinition job = catalog.Contract("contrato-02");
            if (job.ScenePath == QuintaRevisionGenerator.ScenePath) return;
            if (job.HasScene && job.ScenePath != CarnitaSceneGenerator.ScenePath)
                throw new InvalidOperationException("Contrato 02 apunta a otra escena. Se conserva la configuración existente.");
            job.Configure(job.Identifier, "La carnita se salió de control", "Toño",
                "Invitó a seis y llegaron cuarenta. Rescata el patio, el asador y lo poco que queda de su reputación. 28 residuos, 12 manchas y 4 sillas.",
                850, CarnitaSceneGenerator.ScenePath, false, "contrato-01", 5, new[] { "extra-1", "extra-2", "extra-3", "extra-4", "extra-5" });
            var messages = catalog.Messages.ToList();
            BusinessMessage next = messages.FirstOrDefault(item => item.Identifier == "chayo-siguiente");
            if (next != null) next.Body = "Buen jale. Toño ya mandó la dirección de la carnita. Puedes aceptar su contrato y llevar tus mejoras.";
            Add("tono-encargo", "Toño", "Éramos seis. Llegaron unos primos y luego otros cuarenta. Recupera mis cinco cosas: van $50 por cada una.", "contrato-01");
            Add("tono-gracias", "Toño", "No sé qué chingados pasó aquí, pero quedó mejor que antes. Las próximas seis personas vienen con acta de nacimiento.", "contrato-02");
            Add("chayo-cierre", "Doña Chayo", "Dos jales, cero preguntas. Ya eres experto nacional en borrar pedas. SinRastro queda abierto para practicar y revisar tu empresa.", "contrato-02");
            catalog.Configure(catalog.Contracts, catalog.Upgrades, messages.ToArray(), catalog.HomeScene);
            EditorUtility.SetDirty(job); EditorUtility.SetDirty(catalog);
            EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
            if (!existing.Any(item => item.path == CarnitaSceneGenerator.ScenePath))
                EditorBuildSettings.scenes = existing.Concat(new[] { new EditorBuildSettingsScene(CarnitaSceneGenerator.ScenePath, true) }).ToArray();
            else if (existing.Any(item => item.path == CarnitaSceneGenerator.ScenePath && !item.enabled))
                EditorBuildSettings.scenes = existing.Select(item => item.path == CarnitaSceneGenerator.ScenePath ? new EditorBuildSettingsScene(item.path, true) : item).ToArray();
            AssetDatabase.SaveAssets();

            void Add(string id, string sender, string body, string required)
            {
                if (!messages.Any(item => item.Identifier == id))
                    messages.Add(new BusinessMessage { Identifier = id, Sender = sender, Body = body, RequiredContract = required });
            }
        }
    }
}
