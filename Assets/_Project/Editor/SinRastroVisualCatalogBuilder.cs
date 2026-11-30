using System;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.UI;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static class SinRastroVisualCatalogBuilder
    {
        private const string Folder="Assets/_Project/Resources/UI/SinRastro";
        public static void EnsureForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("Usar la copia aislada de verificación.");
            const string path=Folder+"/Visuales.asset";
            if(AssetDatabase.LoadAssetAtPath<SinRastroVisualCatalog>(path)!=null) { EditorApplication.Exit(0); return; }
            var catalog=AssetDatabase.LoadAssetAtPath<CampaignCatalog>("Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset");
            var missions=AssetDatabase.FindAssets("t:MissionDefinition").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<MissionDefinition>).ToArray();
            var visuals=ScriptableObject.CreateInstance<SinRastroVisualCatalog>();
            visuals.Configure(catalog.Contracts.Select((job,index)=>new SinRastroContractVisual{identifier=job.Identifier,mission=missions.Single(item=>item.ScenePath==job.ScenePath),preview=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"/Contrato0"+(index+1)+".png")}).ToArray());
            AssetDatabase.CreateAsset(visuals,path); AssetDatabase.SaveAssets(); EditorApplication.Exit(0);
        }
    }
}
