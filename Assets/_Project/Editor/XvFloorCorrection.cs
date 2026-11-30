using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class XvFloorCorrection
    {
        public const string MeshPath="Assets/_Project/Art/LosXV/BaseExteriorSinSolape.asset";
        private const string WorldName="Salón Los XV · recinto y colonia";

        [MenuItem("Aqui No Paso Nada/Hito 4C/Corregir solape del piso del salón")]
        public static void ApplyToOfficialScene()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath);
            ApplyToLoadedScene();
        }

        public static void ApplyForBatch()
        {
            try
            {
                EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath);
                ApplyToLoadedScene();
                EditorApplication.Exit(0);
            }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }

        public static bool ApplyToLoadedScene()
        {
            var scene=SceneManager.GetActiveScene();
            if(scene.path!=XvSceneGenerator.ScenePath) throw new InvalidOperationException("La corrección requiere la escena oficial del contrato 3.");
            Transform world=scene.GetRootGameObjects().Single(item=>item.name==WorldName).transform;
            bool changed=PrepareGeometry(world);
            MeshRenderer source=world.GetComponentsInChildren<MeshRenderer>(true).Single(item=>item.name=="Base continua del recinto");
            changed=EnvironmentMeshBaker.RebuildMaterials(world,source.sharedMaterial) || changed;
            if(changed)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("No se pudo guardar la corrección del piso.");
                AssetDatabase.SaveAssets();
            }
            return changed;
        }

        internal static bool PrepareGeometry(Transform world)
        {
            Physics.SyncTransforms();
            MeshFilter foundation=world.GetComponentsInChildren<MeshFilter>(true).Single(item=>item.name=="Base continua del recinto");
            BoxCollider outer=foundation.GetComponent<BoxCollider>();
            BoxCollider hall=world.GetComponentsInChildren<BoxCollider>(true).Single(item=>item.name=="Suelo principal 32 x 27");
            if(outer==null || hall==null) throw new InvalidOperationException("La base y el salón requieren sus BoxCollider originales.");
            Bounds outside=outer.bounds,inside=hall.bounds;
            if(inside.min.x<=outside.min.x || inside.max.x>=outside.max.x || inside.min.z<=outside.min.z || inside.max.z>=outside.max.z)
                throw new InvalidOperationException("El piso del salón debe quedar dentro de la base del recinto.");
            Mesh replacement=CreateRing(foundation.transform,outside,inside);
            Mesh asset=AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            bool changed=false;
            if(asset==null)
            {
                CampaignAssetsBuilder.EnsureFolder(XvFurnitureAssets.Root);
                asset=replacement; AssetDatabase.CreateAsset(asset,MeshPath); changed=true;
            }
            else
            {
                if(!asset.vertices.SequenceEqual(replacement.vertices) || !asset.triangles.SequenceEqual(replacement.triangles) || !asset.uv.SequenceEqual(replacement.uv))
                {
                    EditorUtility.CopySerialized(replacement,asset); EditorUtility.SetDirty(asset); changed=true;
                }
                Object.DestroyImmediate(replacement);
            }
            if(foundation.sharedMesh!=asset) { foundation.sharedMesh=asset; changed=true; }
            return changed;
        }

        private static Mesh CreateRing(Transform owner,Bounds outside,Bounds inside)
        {
            var vertices=new Vector3[16]; var triangles=new int[24]; var uv=new Vector2[16];
            Rect[] strips={Rect.MinMaxRect(outside.min.x,outside.min.z,outside.max.x,inside.min.z),
                Rect.MinMaxRect(outside.min.x,inside.max.z,outside.max.x,outside.max.z),
                Rect.MinMaxRect(outside.min.x,inside.min.z,inside.min.x,inside.max.z),
                Rect.MinMaxRect(inside.max.x,inside.min.z,outside.max.x,inside.max.z)};
            for(int index=0;index<strips.Length;index++)
            {
                Rect rectangle=strips[index]; int vertex=index*4,triangle=index*6;
                vertices[vertex]=owner.InverseTransformPoint(new Vector3(rectangle.xMin,outside.max.y,rectangle.yMin));
                vertices[vertex+1]=owner.InverseTransformPoint(new Vector3(rectangle.xMin,outside.max.y,rectangle.yMax));
                vertices[vertex+2]=owner.InverseTransformPoint(new Vector3(rectangle.xMax,outside.max.y,rectangle.yMax));
                vertices[vertex+3]=owner.InverseTransformPoint(new Vector3(rectangle.xMax,outside.max.y,rectangle.yMin));
                triangles[triangle]=vertex; triangles[triangle+1]=vertex+1; triangles[triangle+2]=vertex+2;
                triangles[triangle+3]=vertex; triangles[triangle+4]=vertex+2; triangles[triangle+5]=vertex+3;
            }
            for(int index=0;index<vertices.Length;index++) uv[index]=new Vector2(vertices[index].x+.5f,vertices[index].z+.5f);
            var mesh=new Mesh{name="Base exterior del salón · hueco para loseta interior",vertices=vertices,triangles=triangles,uv=uv};
            mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds(); return mesh;
        }
    }
}
