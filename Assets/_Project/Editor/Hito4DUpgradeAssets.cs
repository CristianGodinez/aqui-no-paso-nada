using System;
using System.Collections.Generic;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Tools;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static class Hito4DUpgradeAssets
    {
        private const string Folder="Assets/_Project/ScriptableObjects/Campaign";
        public static void InstallForBatch()
        {
            try
            {
                CampaignCatalog catalog=AssetDatabase.LoadAssetAtPath<CampaignCatalog>(Folder+"/CatalogoSinRastro.asset");
                Ensure(catalog); AssetDatabase.SaveAssets(); EditorApplication.Exit(0);
            }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        public static void Ensure(CampaignCatalog catalog)
        {
            var products=new List<UpgradeDefinition>();
            string[][] ids={new[]{"esponja-reforzada","esponja-microfibra","esponja-premium"},new[]{"trapeador-profesional","trapeador-industrial","trapeador-rendimiento"},
                new[]{"bolsa-reforzada","bolsa-grande","bolsa-industrial"},new[]{"guantes-resistentes","guantes-profesionales","guantes-industriales"},new[]{"detector-afinado","detector-avanzado","detector-profesional"}};
            string[][] names={new[]{"Esponja reforzada","Esponja de microfibra","Esponja profesional premium"},new[]{"Trapeador profesional","Trapeador industrial","Trapeador de alto rendimiento"},
                new[]{"Bolsa reforzada","Bolsa grande","Bolsa industrial"},new[]{"Guantes resistentes","Guantes profesionales","Guantes industriales"},new[]{"Detector afinado","Detector avanzado","Detector profesional"}};
            int[][] prices={new[]{250,200,250},new[]{400,200,250},new[]{75,125,200},new[]{100,150,200},new[]{100,125,175}};
            float[] spongeSpeed={1.75f,2.10f,2.50f},spongeRadius={1.10f,1.18f,1.28f},mopSpeed={1.25f,1.55f,1.90f},mopRadius={1f,1.12f,1.25f};
            float[] bagRange={3f,3.15f,3.3f},chain={.7f,.9f,1.2f},gloveRange={3.1f,3.25f,3.5f},gloveMargin={.13f,.15f,.18f},carrySpeed={1.04f,1.08f,1.12f};
            float[] duration={4f,5f,6f},cooldown={8f,7f,6f},distance={70f,85f,100f};
            for(int branch=0;branch<5;branch++) for(int tier=0;tier<3;tier++)
            {
                UpgradeDefinition old=catalog.Upgrade(ids[branch][tier]);
                string path=old!=null?AssetDatabase.GetAssetPath(old):Folder+"/Mejora_"+ids[branch][tier]+".asset";
                UpgradeDefinition product=AssetDatabase.LoadAssetAtPath<UpgradeDefinition>(path); bool created=product==null;
                if(created)
                {
                    product=ScriptableObject.CreateInstance<UpgradeDefinition>();
                    ToolKind tool=branch==0?ToolKind.Sponge:branch==1?ToolKind.Mop:ToolKind.TrashBag;
                    product.Configure(ids[branch][tier],names[branch][tier],tool,prices[branch][tier],branch<2?"contrato-01":null,
                        branch==0?spongeSpeed[tier]:branch==1?mopSpeed[tier]:1f,branch==0?spongeRadius[tier]:branch==1?mopRadius[tier]:1f);
                    AssetDatabase.CreateAsset(product,path);
                }
                if(created || branch<2 && tier==0)
                {
                    var effects=new UpgradeEffects();
                    if(branch==2) { effects.pickupRange=bagRange[tier]; effects.pickupCount=tier+1; effects.chainRadius=chain[tier]; }
                    if(branch==3) { effects.placementRange=gloveRange[tier]; effects.aimScreenMargin=gloveMargin[tier]; effects.carrySpeed=carrySpeed[tier]; }
                    if(branch==4) { effects.highlightDuration=duration[tier]; effects.highlightCooldown=cooldown[tier]; effects.highlightDistance=distance[tier]; }
                    string summary=branch==0?"Espuma de élite · Limpieza localizada más potente.":branch==1?"El terror de los pisos · Barre más superficie.":branch==2?"Tragabasura · Recogida visible en grupos cercanos.":branch==3?"Manos de acero · Transporte y colocación más cómodos.":"Ojo de halcón · Más tiempo para encontrar el desorden.";
                    product.ConfigureTier((UpgradeBranch)branch,tier+1,tier>0?ids[branch][tier-1]:null,effects,summary); EditorUtility.SetDirty(product);
                }
                products.Add(product);
            }
            catalog.Configure(catalog.Contracts,products.ToArray(),catalog.Messages,catalog.HomeScene); EditorUtility.SetDirty(catalog);
        }
    }
}
