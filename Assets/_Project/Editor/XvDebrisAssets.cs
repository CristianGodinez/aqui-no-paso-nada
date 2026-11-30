using System.Linq;
using UnityEditor;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.XvGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class XvDebrisAssets
    {
        internal const string Folder="Assets/_Project/Prefabs/Party";
        internal static GameObject Get(int variant)
        {
            string path=Folder+"/RestosFiestaXV_"+variant+".prefab";
            GameObject existing=AssetDatabase.LoadAssetAtPath<GameObject>(path); if(existing!=null) return existing;
            CampaignAssetsBuilder.EnsureFolder(Folder);
            Transform root=Group("Restos de fiesta vinculados");
            for(int index=0;index<8;index++)
            {
                float angle=index*2.39996f+variant; float radius=.12f+(index%3)*.055f;
                Vector3 point=new Vector3(Mathf.Cos(angle)*radius,.012f,Mathf.Sin(angle)*radius);
                GameObject scrap;
                if((index+variant)%4==0)
                {
                    scrap=Shape(PrimitiveType.Sphere,"Resto de pastel y botana",root,point+Vector3.up*.02f,new Vector3(.09f,.045f,.075f),G.Gold);
                }
                else if((index+variant)%4==1)
                {
                    scrap=Box("Servilleta arrugada",root,point,new Vector3(.12f,.008f,.095f),G.White,false);
                }
                else if((index+variant)%4==2)
                {
                    scrap=Cylinder("Vaso aplastado",root,point+Vector3.up*.025f,new Vector3(.065f,.024f,.095f),G.Rose);
                }
                else
                {
                    scrap=Box("Envoltura de botana",root,point,new Vector3(.10f,.018f,.14f),G.Gold,false);
                }
                scrap.transform.localRotation=Quaternion.Euler(index%3*8f,index*57f,variant*3f);
            }
            if(variant%2==0) Cylinder("Plato con restos",root,new Vector3(.12f,.017f,.07f),new Vector3(.24f,.012f,.24f),G.White);
            else
            {
                GameObject balloon=Shape(PrimitiveType.Sphere,"Globo tronado",root,new Vector3(.10f,.022f,.06f),new Vector3(.17f,.035f,.14f),G.Rose);
                balloon.transform.localRotation=Quaternion.Euler(0f,variant*31f,0f);
            }
            EnvironmentMeshBaker.Bake(root,"Assets/_Project/Art/LosXV/RestosFiesta/Variante"+variant);
            foreach(Transform child in root.Cast<Transform>().ToArray()) if(!child.name.StartsWith("Geometría agrupada")) Object.DestroyImmediate(child.gameObject);
            GameObject result=PrefabUtility.SaveAsPrefabAsset(root.gameObject,path); Object.DestroyImmediate(root.gameObject); return result;
        }
    }
}
