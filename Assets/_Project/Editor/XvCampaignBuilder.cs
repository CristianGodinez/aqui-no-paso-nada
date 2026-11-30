using System;
using System.Linq;
using AquiNoPasoNada.Campaign;
using UnityEditor;

namespace AquiNoPasoNada.Editor
{
    internal static class XvCampaignBuilder
    {
        internal static ContractDefinition Contract()
        {
            const string path=CampaignAssetsBuilder.Root+"/Contrato03.asset";
            ContractDefinition job=AssetDatabase.LoadAssetAtPath<ContractDefinition>(path);
            if(job!=null)
            {
                if(job.ScenePath!=XvSceneGenerator.ScenePath) throw new InvalidOperationException("El contrato 3 ya apunta a otra escena. No se sobrescribe.");
                return job;
            }
            job=UnityEngine.ScriptableObject.CreateInstance<ContractDefinition>(); job.name="Contrato03";
            job.Configure("contrato-03","Los XV de la destrucción","Marisol",
                "Una fiesta fuera de control: 143 grupos de residuos y vajilla usada, 19 manchas y 88 sillas por acomodar. Todo el desorden se recoge, se limpia o se devuelve a su lugar.",
                1600,XvSceneGenerator.ScenePath,false,"contrato-02",5,XvObjectivesBuilder.BonusIds,100);
            AssetDatabase.CreateAsset(job,path); return job;
        }

        internal static void Install()
        {
            CampaignCatalog catalog=CampaignAssetsBuilder.Create();
            ContractDefinition job=Contract();
            var contracts=catalog.Contracts.ToList();
            if(contracts.All(item=>item.Identifier!=job.Identifier)) contracts.Add(job);
            var messages=catalog.Messages.ToList();
            BusinessMessage next=messages.FirstOrDefault(item=>item.Identifier=="chayo-cierre");
            if(next!=null) next.Body="Dos jales, cero preguntas. Ya eres experto nacional en borrar pedas. Marisol ya dejó las llaves del salón: falta Los XV de la destrucción para cerrar la campaña.";
            Add("marisol-encargo","Marisol","Mijo, dijeron que sería elegante y encontraron un zapato junto al pastel. La tiara, el zapato, la USB, el micrófono y el ramo pagan $100 cada uno. Que el dueño no se entere.","contrato-02");
            Add("marisol-gracias","Marisol","El salón quedó impecable. Diremos que fue una fiesta íntima, aunque la intimidad se la acabaron a las once. Valentina recuperó hasta el zapato.","contrato-03");
            Add("chayo-final","Doña Chayo","Tres desastres y ni una pregunta. Tu empresa ya tiene reputación: te recomiendan hasta los que juran que nunca hicieron fiesta. Aquí no pasó nada, mijo. Nada que no pudieras limpiar.","contrato-03");
            catalog.Configure(contracts.ToArray(),catalog.Upgrades,messages.ToArray(),catalog.HomeScene);
            EditorUtility.SetDirty(catalog);
            EditorBuildSettingsScene[] scenes=EditorBuildSettings.scenes;
            EditorBuildSettings.scenes=scenes.Any(item=>item.path==XvSceneGenerator.ScenePath)
                ? scenes.Select(item=>item.path==XvSceneGenerator.ScenePath?new EditorBuildSettingsScene(item.path,true):item).ToArray()
                : scenes.Concat(new[]{new EditorBuildSettingsScene(XvSceneGenerator.ScenePath,true)}).ToArray();
            AssetDatabase.SaveAssets();

            void Add(string id,string sender,string body,string requirement)
            {
                if(messages.All(item=>item.Identifier!=id))
                    messages.Add(new BusinessMessage{Identifier=id,Sender=sender,Body=body,RequiredContract=requirement});
            }
        }
    }
}
