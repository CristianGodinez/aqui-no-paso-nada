using System;
using System.IO;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static class Hito5CAssets
    {
        [MenuItem("Aqui No Paso Nada/Hito 5C/Crear recursos de respuesta ausentes")]
        public static void EnsureResources()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            Folder("Assets/_Project/Resources/Tools"); Folder("Assets/_Project/Audio/Hito5C");
            const string path="Assets/_Project/Resources/Tools/RespuestaHerramientas.asset";
            if(AssetDatabase.LoadAssetAtPath<ToolResponseSettings>(path)==null)
            {
                var settings=ScriptableObject.CreateInstance<ToolResponseSettings>();
                settings.pickup=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/Hito5C/BolsaRecoger_Usuario.mp3")??Sound("RecogerBolsa",0); settings.furniturePlaced=AssetDatabase.LoadAssetAtPath<AudioClip>(PresentationCleanup.CompletionAudio)??Sound("SillaAcomodada",1); settings.furnitureImpact=Sound("GolpeSilla",2);
                settings.taskCompleted=AssetDatabase.LoadAssetAtPath<AudioClip>(PresentationCleanup.CompletionAudio);
                AssetDatabase.CreateAsset(settings,path);
            }
            AssetDatabase.SaveAssets();
        }
        public static void InstallForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("Usar la copia aislada de verificación.");
            try { EnsureResources(); Hito5CGripAssets.Ensure(); Hito5CFpsAssets.Ensure(); ImproveShadow(); AssetDatabase.SaveAssets(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void ImproveShadow()
        {
            const string path="Assets/_Project/Resources/Player/SombraJugador.prefab";
            GameObject root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                PlayerShadowBody body=root.GetComponent<PlayerShadowBody>();
                Material material=root.GetComponentInChildren<Renderer>().sharedMaterial;
                Transform Part(string name,PrimitiveType type)
                {
                    Transform found=root.transform.Find(name); if(found!=null) return found;
                    GameObject part=GameObject.CreatePrimitive(type); part.name=name; part.transform.SetParent(root.transform,false);
                    UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
                    MeshRenderer renderer=part.GetComponent<MeshRenderer>(); renderer.sharedMaterial=material; renderer.shadowCastingMode=ShadowCastingMode.ShadowsOnly; renderer.receiveShadows=false;
                    return part.transform;
                }
                body.ConfigureLimbs(Part("Cuello",PrimitiveType.Sphere),Part("Antebrazo izquierdo",PrimitiveType.Capsule),Part("Antebrazo derecho",PrimitiveType.Capsule),Part("Mano izquierda",PrimitiveType.Sphere),Part("Mano derecha",PrimitiveType.Sphere));
                GameObject sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                foreach(string name in new[]{"Torso","Cadera","Cabeza","Pie izquierdo","Pie derecho"})
                {
                    Transform part=root.transform.Find(name); if(part!=null) part.GetComponent<MeshFilter>().sharedMesh=sphere.GetComponent<MeshFilter>().sharedMesh;
                }
                UnityEngine.Object.DestroyImmediate(sphere);
                body.Pose(1.8f,0f,0f);
                foreach(Renderer renderer in root.GetComponentsInChildren<Renderer>()) renderer.shadowCastingMode=ShadowCastingMode.ShadowsOnly;
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static AudioClip Sound(string name,int kind)
        {
            string path="Assets/_Project/Audio/Hito5C/"+name+".wav";
            AudioClip existing=AssetDatabase.LoadAssetAtPath<AudioClip>(path); if(existing!=null) return existing;
            const int rate=44100; int count=Mathf.RoundToInt(rate*(kind==0?.22f:kind==1?.28f:.34f));
            var random=new System.Random(7501+kind); float low=0f;
            using(var writer=new BinaryWriter(File.Create(path)))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36+count*2); writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16); writer.Write((short)1); writer.Write((short)1); writer.Write(rate); writer.Write(rate*2); writer.Write((short)2); writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(count*2);
                for(int index=0;index<count;index++)
                {
                    float t=index/(float)rate,unit=index/(float)count;
                    low=Mathf.Lerp(low,(float)random.NextDouble()*2f-1f,kind==2?.1f:.4f);
                    float envelope=Mathf.Min(1f,t*200f)*Mathf.Pow(1f-unit,kind==0?1.5f:3f);
                    float value=kind==0?low*(.12f+.17f*Mathf.Sin(unit*Mathf.PI)):
                        kind==1?Mathf.Sin(t*(unit<.35f?740f:988f)*Mathf.PI*2f)*.16f+low*.08f:
                        Mathf.Sin(t*(130f-55f*unit)*Mathf.PI*2f)*.3f+low*.45f;
                    writer.Write((short)(Mathf.Clamp(value*envelope,-1f,1f)*short.MaxValue));
                }
            }
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
        private static void Folder(string path)
        {
            if(AssetDatabase.IsValidFolder(path)) return;
            string parent=Path.GetDirectoryName(path).Replace('\\','/'); Folder(parent); AssetDatabase.CreateFolder(parent,Path.GetFileName(path));
        }
    }
}
