using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class ProjectGameAudit
    {
        public const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/GameAudit/";
        public static void FinishPresentationForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                Directory.CreateDirectory(Evidence);
                var scene=EditorSceneManager.OpenScene(MissionRevisionGenerator.ScenePath); string before=ObjectivePoses();
                if(PresentationCleanup.RemoveApartmentBackdropColliders())
                {
                    if(before!=ObjectivePoses()) throw new InvalidOperationException("Se alteraron objetivos al retirar físicas de fondo.");
                    EditorSceneManager.SaveScene(scene);
                }
                AssetDatabase.SaveAssets(); EditorApplication.Exit(0);
            }
            catch(Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        private static string ObjectivePoses()=>string.Join("|",Object.FindObjectsByType<MonoBehaviour>().Where(item=>item is TrashPickup || item is CleanableStain || item is CarryableFurniture).OrderBy(item=>item.name).Select(item=>item.name+item.transform.position.ToString("R")+item.transform.rotation.ToString("R")+item.transform.localScale.ToString("R")));
        public static void AlignGroundForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                var scene=EditorSceneManager.OpenScene(QuintaRevisionGenerator.ScenePath); string before=ObjectivePoses(); var surfaces=new List<GameObject>(); var report=new List<string>();
                foreach(MeshFilter filter in Object.FindObjectsByType<MeshFilter>().Where(item=>item.name.StartsWith("Geometría agrupada")))
                {
                    var obj=new GameObject("Sonda temporal del suelo"); obj.transform.SetPositionAndRotation(filter.transform.position,filter.transform.rotation); obj.transform.localScale=filter.transform.lossyScale;
                    obj.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh; surfaces.Add(obj);
                }
                Physics.SyncTransforms();
                float Offset(Transform root)
                {
                    float top=float.NegativeInfinity;
                    foreach(float x in new[]{-.24f,.24f}) foreach(float z in new[]{-.23f,.23f})
                    {
                        Vector3 foot=root.TransformPoint(new Vector3(x,0f,z));
                        foreach(GameObject surface in surfaces) if(surface.GetComponent<MeshCollider>().Raycast(new Ray(foot+Vector3.up*.1f,Vector3.down),out RaycastHit hit,.2f)) top=Mathf.Max(top,hit.point.y);
                    }
                    if(float.IsNegativeInfinity(top)) throw new InvalidOperationException("No hay suelo visible para "+root.name);
                    float offset=(top+.001f-root.position.y)/root.lossyScale.y;
                    if(Mathf.Abs(offset*root.lossyScale.y)>.03f) throw new InvalidOperationException("La corrección supera tres centímetros: "+root.name);
                    return offset;
                }
                foreach(CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
                {
                    if(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(chair.gameObject)!=MeshyChairAssets.PrefabPath) throw new InvalidOperationException("Modelo inesperado: "+chair.Identifier);
                    var data=new SerializedObject(chair); Transform visual=chair.transform.GetChild(0); BoxCollider body=chair.GetComponent<BoxCollider>();
                    bool configured=data.FindProperty("groundedVisual").objectReferenceValue!=null;
                    Vector3 visualBase=configured?data.FindProperty("groundedVisualBase").vector3Value:visual.localPosition;
                    Vector3 bodyBase=configured?data.FindProperty("groundedColliderBase").vector3Value:body.center;
                    float initial=Offset(chair.transform),placed=Offset(chair.Destination);
                    data.FindProperty("groundedVisual").objectReferenceValue=visual; data.FindProperty("groundedCollider").objectReferenceValue=body;
                    data.FindProperty("groundedVisualBase").vector3Value=visualBase; data.FindProperty("groundedColliderBase").vector3Value=bodyBase;
                    data.FindProperty("groundOffset").floatValue=initial; data.FindProperty("placementGroundOffset").floatValue=placed; data.ApplyModifiedPropertiesWithoutUndo();
                    visual.localPosition=visualBase+Vector3.up*initial; body.center=bodyBase+Vector3.up*initial;
                    Transform marker=chair.MarkerTransform.GetChild(0); marker.localPosition=Vector3.up*placed;
                    foreach(Object item in new Object[]{chair,visual,body,marker}) PrefabUtility.RecordPrefabInstancePropertyModifications(item);
                    report.Add(chair.Identifier+" · modelo inicial "+initial.ToString("F6")+" · destino "+placed.ToString("F6")+" · raíces conservadas");
                }
                foreach(GameObject surface in surfaces) Object.DestroyImmediate(surface);
                if(before!=ObjectivePoses()) throw new InvalidOperationException("No se permite cambiar las poses de objetivos ni destinos.");
                EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets(); File.WriteAllLines(Evidence+"GroundAlignment.txt",report); EditorApplication.Exit(0);
            }
            catch(Exception error) {Debug.LogException(error); EditorApplication.Exit(1);}
        }
        public static void InspectGroundForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                EditorSceneManager.OpenScene(QuintaRevisionGenerator.ScenePath); var surfaces=new List<GameObject>(); var report=new List<string>();
                MeshFilter[] original=Object.FindObjectsByType<MeshFilter>();
                foreach(MeshFilter filter in original.Where(item=>item.name.StartsWith("Geometría agrupada")))
                {
                    var obj=new GameObject("Auditoría · "+filter.name); obj.transform.SetPositionAndRotation(filter.transform.position,filter.transform.rotation); obj.transform.localScale=filter.transform.lossyScale;
                    obj.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh; surfaces.Add(obj);
                }
                Physics.SyncTransforms();
                foreach(CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>().OrderBy(item=>item.Identifier))
                foreach(Transform root in new[]{chair.transform,chair.Destination})
                {
                    var gaps=new List<float>();
                    foreach(float x in new[]{-.24f,.24f}) foreach(float z in new[]{-.23f,.23f})
                    {
                        Vector3 foot=root.TransformPoint(new Vector3(x,MeshyChairAssets.VisualBounds(root.gameObject).min.y,z)); float top=float.NegativeInfinity;
                        foreach(GameObject surface in surfaces) if(surface.GetComponent<MeshCollider>().Raycast(new Ray(foot+Vector3.up*.1f,Vector3.down),out RaycastHit hit,.2f)) top=Mathf.Max(top,hit.point.y);
                        gaps.Add(foot.y-top);
                    }
                    report.Add(chair.Identifier+" / "+root.name+" · separación del suelo visible: "+string.Join(", ",gaps.Select(gap=>gap.ToString("F4")))+" m");
                    if(gaps.Min()>.002f || gaps.Max()>.013f)
                    foreach(MeshFilter mesh in original.Where(item=>!item.name.StartsWith("Geometría agrupada") && item.sharedMesh!=null && Mathf.Abs(Vector3.Dot(item.transform.up,Vector3.up))>.999f && item.sharedMesh.bounds.size.y*Mathf.Abs(item.transform.lossyScale.y)<.04f))
                    {
                        Bounds bounds=mesh.sharedMesh.bounds; Vector3 local=mesh.transform.InverseTransformPoint(root.position); float top=mesh.transform.TransformPoint(bounds.center+Vector3.up*bounds.extents.y).y;
                        if(top<0f || top>.08f || local.x<bounds.min.x || local.x>bounds.max.x || local.z<bounds.min.z || local.z>bounds.max.z) continue;
                        report.Add("    Fuente horizontal: "+Hierarchy(mesh.transform)+" · cota="+top.ToString("F4")+" · renderer="+mesh.GetComponent<Renderer>()?.enabled+" · sombra="+mesh.GetComponent<Renderer>()?.shadowCastingMode);
                    }
                }
                foreach(GameObject surface in surfaces) Object.DestroyImmediate(surface);
                File.WriteAllLines(Evidence+"VisibleGroundAudit.txt",report); EditorApplication.Exit(0);
            }
            catch(Exception error) {Debug.LogException(error); EditorApplication.Exit(1);}
        }
        public static void InspectForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                if(!Application.persistentDataPath.Contains("AquiNoPasoNada_Auditoria")) throw new InvalidOperationException("Falta el perfil aislado de auditoría.");
                Directory.CreateDirectory(Evidence);
                string[] paths={UI.TitleScreen.ScenePath,SinRastroSceneGenerator.ScenePath,MissionRevisionGenerator.ScenePath,QuintaRevisionGenerator.ScenePath,XvSceneGenerator.ScenePath};
                var result=new Audit{unity=Application.unityVersion,persistentPath=Application.persistentDataPath,scenes=paths.Select(Inspect).ToArray()};
                var duplicates=new Dictionary<string,List<string>>(StringComparer.Ordinal);
                foreach(string path in AssetDatabase.GetAllAssetPaths().Where(path=>path.StartsWith("Assets/",StringComparison.Ordinal)))
                {
                    string id=AssetDatabase.AssetPathToGUID(path); if(string.IsNullOrEmpty(id)) continue;
                    if(!duplicates.TryGetValue(id,out var files)) duplicates.Add(id,files=new List<string>()); files.Add(path);
                }
                result.duplicateGuids=duplicates.Values.Where(files=>files.Count>1).Select(files=>string.Join(" | ",files)).ToArray();
                result.missingMetadata=AssetDatabase.GetAllAssetPaths().Where(path=>path.StartsWith("Assets/_Project/",StringComparison.Ordinal) && string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path))).ToArray();
                File.WriteAllText(Evidence+"Structure.json",JsonUtility.ToJson(result,true)); ExportPartyMeshes(); EditorApplication.Exit(0);
            }
            catch(Exception error) {Debug.LogException(error); EditorApplication.Exit(1);}
        }
        public static void InspectBatchesForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath); Transform world=Object.FindObjectsByType<Transform>().Single(item=>item.name=="Salón Los XV · recinto y colonia");
                MeshRenderer[] all=world.GetComponentsInChildren<MeshRenderer>(true); var lines=new List<string>();
                foreach(MeshRenderer batch in all.Where(item=>item.name.StartsWith("Geometría agrupada")))
                {
                    MeshRenderer[] sources=all.Where(item=>!item.name.StartsWith("Geometría agrupada") && item.GetComponent<TMPro.TMP_Text>()==null && item.GetComponent<MeshFilter>()?.sharedMesh!=null && item.sharedMaterials.Length==1 && item.sharedMaterial==batch.sharedMaterial && item.shadowCastingMode!=ShadowCastingMode.Off).ToArray();
                    int Count(IEnumerable<MeshRenderer> items)=>items.Sum(item=>item.GetComponent<MeshFilter>().sharedMesh.vertexCount);
                    lines.Add(batch.name+" · batch="+batch.GetComponent<MeshFilter>().sharedMesh.vertexCount+" · fuentes="+Count(sources)+" · activas="+Count(sources.Where(item=>item.gameObject.activeInHierarchy))+" · deshabilitadas="+Count(sources.Where(item=>!item.enabled))+" · habilitadas="+Count(sources.Where(item=>item.enabled)));
                    foreach(MeshRenderer item in sources.Where(item=>item.enabled || !item.gameObject.activeInHierarchy)) lines.Add("    "+Hierarchy(item.transform)+" · "+item.GetComponent<MeshFilter>().sharedMesh.vertexCount+" · activo="+item.gameObject.activeInHierarchy+" · enabled="+item.enabled);
                }
                File.WriteAllLines(Evidence+"BatchAudit.txt",lines); EditorApplication.Exit(0);
            }
            catch(Exception error) {Debug.LogException(error); EditorApplication.Exit(1);}
        }
        public static void RefreshStaticBatchesForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                var changed=new HashSet<string>(); string backup="C:/Proyectos/AquiNoPasoNada/Logs/GameAudit/BeforeBatches/"; Directory.CreateDirectory(backup);
                foreach(string path in new[]{MissionRevisionGenerator.ScenePath,QuintaRevisionGenerator.ScenePath,XvSceneGenerator.ScenePath})
                {
                    EditorSceneManager.OpenScene(path); string poses=ObjectivePoses();
                    foreach(MeshRenderer batch in Object.FindObjectsByType<MeshRenderer>().Where(IsEnvironmentBatch))
                    {
                        Transform root=batch.transform.parent;
                        MeshRenderer[] sources=CurrentBatchSources(batch);
                        var expected=new Mesh{name="Entorno · "+batch.sharedMaterial.name,indexFormat=IndexFormat.UInt32};
                        if(sources.Length>0) expected.CombineMeshes(sources.Select(item=>new CombineInstance{mesh=item.GetComponent<MeshFilter>().sharedMesh,transform=root.worldToLocalMatrix*item.transform.localToWorldMatrix}).ToArray(),true,true);
                        expected.RecalculateBounds(); Mesh actual=batch.GetComponent<MeshFilter>().sharedMesh;
                        if(!actual.vertices.SequenceEqual(expected.vertices) || !actual.triangles.SequenceEqual(expected.triangles) || !actual.normals.SequenceEqual(expected.normals) || !actual.uv.SequenceEqual(expected.uv))
                        {
                            string asset=AssetDatabase.GetAssetPath(actual),copy=backup+AssetDatabase.AssetPathToGUID(asset)+".asset";
                            if(!File.Exists(copy)) File.Copy(asset,copy);
                            EditorUtility.CopySerialized(expected,actual); EditorUtility.SetDirty(actual); changed.Add(asset);
                        }
                        Object.DestroyImmediate(expected);
                    }
                    if(poses!=ObjectivePoses()) throw new InvalidOperationException("Se alteraron raíces de objetivos al actualizar lotes.");
                }
                AssetDatabase.SaveAssets(); File.WriteAllText(Evidence+"ChangedBatches.json",JsonUtility.ToJson(new BatchChanges{paths=changed.OrderBy(item=>item).ToArray()},true)); EditorApplication.Exit(0);
            }
            catch(Exception error) {Debug.LogException(error); EditorApplication.Exit(1);}
        }
        public static MeshRenderer[] CurrentBatchSources(MeshRenderer batch)=>batch.transform.parent.GetComponentsInChildren<MeshRenderer>().Where(item=>!item.enabled && !item.name.StartsWith("Geometría agrupada") && !item.name.StartsWith("Huella") && item.GetComponent<TMPro.TMP_Text>()==null && item.GetComponent<MeshFilter>()?.sharedMesh!=null && item.sharedMaterials.Length==1 && item.sharedMaterial==batch.sharedMaterial && item.shadowCastingMode!=ShadowCastingMode.Off).ToArray();
        public static bool IsEnvironmentBatch(MeshRenderer item)=>item.name.StartsWith("Geometría agrupada") && item.transform.parent!=null && new[]{"Departamento revisado · Hito 3.5","Quinta mexicana · Revisión Hito 4B.5","Salón Los XV · recinto y colonia"}.Contains(item.transform.parent.name);
        [Serializable] private sealed class BatchChanges {public string[] paths;}
        private static void ExportPartyMeshes()
        {
            string folder="C:/Proyectos/AquiNoPasoNada/Logs/GameAudit/Meshes/"; Directory.CreateDirectory(folder);
            foreach(string kind in new[]{"Lata","Botella"})
            {
                string path=kind=="Lata"?LataMeshyAssets.PrefabPath:LaDesveladaAssets.PrefabPath;
                GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path); Mesh mesh=prefab.GetComponentsInChildren<MeshFilter>(true).Select(item=>item.sharedMesh).Distinct().Single();
                Vector3[] vertices=mesh.vertices,normals=mesh.normals; Vector2[] uv=mesh.uv; int[] indices=mesh.triangles;
                using(var writer=new BinaryWriter(File.Create(folder+kind+".bin")))
                {
                    writer.Write(vertices.Length); writer.Write(indices.Length);
                    for(int i=0;i<vertices.Length;i++) {writer.Write(vertices[i].x); writer.Write(vertices[i].y); writer.Write(vertices[i].z); writer.Write(uv[i].x); writer.Write(uv[i].y); writer.Write(normals[i].x); writer.Write(normals[i].y); writer.Write(normals[i].z);}
                    foreach(int index in indices) writer.Write(index);
                }
            }
        }
        private static SceneAudit Inspect(string path)
        {
            var scene=EditorSceneManager.OpenScene(path); GameObject[] roots=scene.GetRootGameObjects(); Transform[] objects=roots.SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).ToArray();
            var issues=new List<string>();
            foreach(Transform item in objects)
            {
                int missing=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject); if(missing>0) issues.Add("MissingScript: "+Hierarchy(item)+" · "+missing);
                foreach(MonoBehaviour script in item.GetComponents<MonoBehaviour>().Where(script=>script!=null && script.GetType().Namespace?.StartsWith("AquiNoPasoNada",StringComparison.Ordinal)==true))
                {
                    var serialized=new SerializedObject(script); SerializedProperty property=serialized.GetIterator();
                    while(property.NextVisible(true)) if(property.propertyType==SerializedPropertyType.ObjectReference && property.objectReferenceValue==null && property.objectReferenceEntityIdValue!=default) issues.Add("MissingReference: "+Hierarchy(item)+" · "+script.GetType().Name+"."+property.propertyPath);
                }
            }
            foreach(string guid in Regex.Matches(File.ReadAllText(path),"guid: ([0-9a-f]{32})").Cast<Match>().Select(match=>match.Groups[1].Value).Distinct())
                if(!guid.StartsWith("0000000000000000",StringComparison.Ordinal) && string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(guid))) issues.Add("MissingGuid: "+guid);
            MeshRenderer[] renderers=roots.SelectMany(root=>root.GetComponentsInChildren<MeshRenderer>()).Where(item=>item.enabled && item.shadowCastingMode!=ShadowCastingMode.ShadowsOnly).ToArray();
            foreach(MeshRenderer renderer in renderers)
            {
                foreach(Material material in renderer.sharedMaterials) if(material==null || material.shader==null || material.shader.name=="Hidden/InternalErrorShader") issues.Add("MissingMaterialOrShader: "+Hierarchy(renderer.transform));
                if(renderer.TryGetComponent<MeshFilter>(out var mesh) && mesh.sharedMesh==null) issues.Add("MissingMesh: "+Hierarchy(renderer.transform));
            }
            var triangles=renderers.Where(item=>item.GetComponent<MeshFilter>()?.sharedMesh!=null).Select(item=>new {renderer=item,mesh=item.GetComponent<MeshFilter>().sharedMesh}).ToArray();
            var output=new SceneAudit{path=path,objects=objects.Length,renderers=renderers.Length,triangles=triangles.Sum(item=>Enumerable.Range(0,item.mesh.subMeshCount).Sum(sub=>(long)item.mesh.GetIndexCount(sub)/3)),colliders=roots.Sum(root=>root.GetComponentsInChildren<Collider>().Length),issues=issues.ToArray(),heavyMeshes=triangles.GroupBy(item=>AssetDatabase.GetAssetPath(item.mesh)+" · "+item.mesh.name).Select(group=>new MeshAudit{path=group.Key,instances=group.Count(),triangles=group.Sum(item=>Enumerable.Range(0,item.mesh.subMeshCount).Sum(sub=>(long)item.mesh.GetIndexCount(sub)/3))}).OrderByDescending(item=>item.triangles).Take(8).ToArray()};
            TrashPickup[] trash=roots.SelectMany(root=>root.GetComponentsInChildren<TrashPickup>(true)).ToArray(); CleanableStain[] stains=roots.SelectMany(root=>root.GetComponentsInChildren<CleanableStain>(true)).ToArray(); CarryableFurniture[] furniture=roots.SelectMany(root=>root.GetComponentsInChildren<CarryableFurniture>(true)).ToArray();
            output.trash=trash.Length; output.stains=stains.Length; output.furniture=furniture.Length;
            output.duplicateObjectives=trash.Select(item=>"trash:"+item.Identifier).Concat(stains.Select(item=>"stain:"+item.Identifier)).Concat(furniture.Select(item=>"furniture:"+item.Identifier)).GroupBy(item=>item).Where(group=>group.Count()>1).Select(group=>group.Key).ToArray();
            FirstPersonController player=roots.SelectMany(root=>root.GetComponentsInChildren<FirstPersonController>()).FirstOrDefault();
            if(player!=null)
            {
                Physics.SyncTransforms(); CharacterController body=player.GetComponent<CharacterController>(); float radius=body.radius*.94f; Vector3 center=player.transform.TransformPoint(body.center); float offset=body.height*.5f-radius;
                output.spawn=player.transform.position; output.spawnObstructions=Physics.OverlapCapsule(center+Vector3.up*offset,center-Vector3.up*offset,radius,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).Where(item=>!item.transform.IsChildOf(player.transform)).Select(item=>Hierarchy(item.transform)).ToArray();
            }
            return output;
        }
        private static string Hierarchy(Transform target)=>target.parent!=null?Hierarchy(target.parent)+"/"+target.name:target.name;
        [Serializable] private sealed class Audit {public string unity,persistentPath; public SceneAudit[] scenes; public string[] duplicateGuids,missingMetadata;}
        [Serializable] private sealed class SceneAudit {public string path; public int objects,renderers,colliders,trash,stains,furniture; public long triangles; public string[] issues,duplicateObjectives,spawnObstructions; public Vector3 spawn; public MeshAudit[] heavyMeshes;}
        [Serializable] private sealed class MeshAudit {public string path; public int instances; public long triangles;}
    }
}
