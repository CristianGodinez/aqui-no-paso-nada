using System;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Tools;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class CampaignAssetsBuilder
    {
        internal const string Root = "Assets/_Project/ScriptableObjects/Campaign";
        internal static CampaignCatalog Create()
        {
            EnsureFolder(Root);
            ContractDefinition first = Asset<ContractDefinition>("Contrato01", item => item.Configure("contrato-01", "La peda del viernes", "Beto",
                "Una reunión de estudio, treinta invitados y tus futuros clientes. Deja el departamento como si nadie hubiera venido.",
                350, MissionRevisionGenerator.ScenePath, true, string.Empty, 3, new[] { "usb-tesis", "credencial", "celular" }));
            ContractDefinition second = Asset<ContractDefinition>("Contrato02", item => item.Configure("contrato-02", "La carnita se salió de control", "Toño",
                "Invitó a seis y llegaron cuarenta. Rescata el patio y el asador: 28 residuos, 12 manchas y 24 sillas, veinte para apilar.",
                850, QuintaRevisionGenerator.ScenePath, false, first.Identifier, 5, new[] { "extra-1", "extra-2", "extra-3", "extra-4", "extra-5" }));
            UpgradeDefinition sponge = Asset<UpgradeDefinition>("EsponjaReforzada", item => item.Configure("esponja-reforzada", "Esponja reforzada", ToolKind.Sponge, 250, first.Identifier, 1.75f, 1.1f));
            UpgradeDefinition mop = Asset<UpgradeDefinition>("TrapeadorProfesional", item => item.Configure("trapeador-profesional", "Trapeador profesional", ToolKind.Mop, 400, first.Identifier));
            ContractDefinition third = XvCampaignBuilder.Contract();
            CampaignCatalog catalog=Asset<CampaignCatalog>("CatalogoSinRastro", item => item.Configure(new[] { first, second, third }, new[] { sponge, mop }, new[]
            {
                new BusinessMessage { Identifier = "chayo-inicio", Sender = "Doña Chayo", Body = "Mijo, bienvenido a SinRastro. Tú limpias; nosotros fingimos que nunca vimos nada." },
                new BusinessMessage { Identifier = "beto-encargo", Sender = "Beto", Body = "Mi jefa ya viene. Si encuentras mi USB de la tesis, la credencial o el celular, van $50 extra por cada uno." },
                new BusinessMessage { Identifier = "beto-gracias", Sender = "Beto", RequiredContract = first.Identifier, Body = "Quedó de lujo. Si preguntan, aquí no pasó ni madres. Ahora sí puedo culpar al perro." },
                new BusinessMessage { Identifier = "chayo-siguiente", Sender = "Doña Chayo", RequiredContract = first.Identifier, Body = "Buen jale. Toño ya mandó la dirección de la carnita. Puedes aceptar su contrato y llevar tus mejoras." },
                new BusinessMessage { Identifier = "tono-encargo", Sender = "Toño", RequiredContract = first.Identifier, Body = "Éramos seis. Llegaron unos primos y luego otros cuarenta. Recupera mis cinco cosas: van $50 por cada una." },
                new BusinessMessage { Identifier = "tono-gracias", Sender = "Toño", RequiredContract = second.Identifier, Body = "No sé qué chingados pasó aquí, pero quedó mejor que antes. Las próximas seis personas vienen con acta de nacimiento." },
                new BusinessMessage { Identifier = "chayo-cierre", Sender = "Doña Chayo", RequiredContract = second.Identifier, Body = "Dos jales, cero preguntas. Ya eres experto nacional en borrar pedas. Falta el tercer contrato obligatorio: Los XV de la destrucción." }
            }, SinRastroSceneGenerator.ScenePath));
            Hito4DUpgradeAssets.Ensure(catalog);
            return catalog;
        }
        private static T Asset<T>(string name, Action<T> configure) where T : ScriptableObject
        {
            string path = Root + "/" + name + ".asset";
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            T item = ScriptableObject.CreateInstance<T>(); item.name = name; configure(item);
            AssetDatabase.CreateAsset(item, path); return item;
        }
        internal static void EnsureFolder(string path)
        {
            string current = "Assets";
            foreach (string part in path.Substring(7).Split('/'))
            {
                string next = current + "/" + part;
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, part);
                current = next;
            }
        }
    }
}
