using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class XvFloorTests
    {
        [SetUp]
        public void Setup() { EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath); Physics.SyncTransforms(); }

        [Test]
        public void VisibleConcreteDoesNotOverlapHallTilesAndSupportHeightIsUnchanged()
        {
            BoxCollider floor=Find("Suelo principal 32 x 27").GetComponent<BoxCollider>();
            MeshFilter foundation=Find("Base continua del recinto");
            MeshFilter concrete=Find("Geometría agrupada · Concreto");
            Assert.That(floor.bounds.max.y,Is.EqualTo(0f).Within(.0001f));
            Assert.That(foundation.GetComponent<BoxCollider>().bounds.max.y,Is.EqualTo(0f).Within(.0001f));
            Assert.That(foundation.GetComponent<BoxCollider>().bounds.size,Is.EqualTo(new Vector3(43f,.3f,39f)));
            Assert.That(AssetDatabase.GetAssetPath(foundation.sharedMesh),Is.EqualTo(XvFloorCorrection.MeshPath));
            Assert.That(foundation.sharedMesh.triangles,Has.Length.EqualTo(24));
            Assert.That(OverlappingArea(foundation,floor.bounds),Is.LessThan(.001f));
            Assert.That(OverlappingArea(concrete,floor.bounds),Is.LessThan(.001f));
            Assert.That(foundation.GetComponent<Renderer>().enabled,Is.False);
            Assert.That(concrete.GetComponent<Renderer>().enabled,Is.True);
            Assert.That(AssetDatabase.AssetPathToGUID(XvSceneGenerator.ScenePath),Is.EqualTo("52b7873f16aa4574b820aeb1cba99139"));
        }

        [Test]
        public void AreaCheckDetectsThePreviousFullCubeOverlap()
        {
            GameObject old=GameObject.CreatePrimitive(PrimitiveType.Cube);
            try
            {
                old.transform.SetPositionAndRotation(new Vector3(3.5f,-.15f,-4.5f),Quaternion.identity);
                old.transform.localScale=new Vector3(43f,.3f,39f);
                Assert.That(OverlappingArea(old.GetComponent<MeshFilter>(),Find("Suelo principal 32 x 27").GetComponent<BoxCollider>().bounds),
                    Is.EqualTo(864f).Within(.01f));
            }
            finally { Object.DestroyImmediate(old); }
        }

        [Test]
        public void ApplyingCorrectionAgainPreservesSceneMeshMetadataAndPhysics()
        {
            string[] paths={XvSceneGenerator.ScenePath,XvSceneGenerator.ScenePath+".meta",XvFloorCorrection.MeshPath,XvFloorCorrection.MeshPath+".meta",
                "Assets/_Project/Art/LosXV/EntornoAgrupado/Concreto.asset","Assets/_Project/Art/LosXV/EntornoAgrupado/Concreto.asset.meta"};
            var before=paths.ToDictionary(item=>item,File.ReadAllBytes);
            Collider[] colliders=Object.FindObjectsByType<Collider>();
            Bounds[] bounds=colliders.Select(item=>item.bounds).ToArray();
            Assert.That(XvFloorCorrection.ApplyToLoadedScene(),Is.False);
            foreach(var entry in before) CollectionAssert.AreEqual(entry.Value,File.ReadAllBytes(entry.Key),entry.Key);
            CollectionAssert.AreEqual(bounds,colliders.Select(item=>item.bounds).ToArray());
        }

        private static MeshFilter Find(string name)=>Object.FindObjectsByType<MeshFilter>().Single(item=>item.name==name);

        private static float OverlappingArea(MeshFilter filter,Bounds hall)
        {
            Vector3[] vertices=filter.sharedMesh.vertices; int[] triangles=filter.sharedMesh.triangles; float area=0f;
            for(int index=0;index<triangles.Length;index+=3)
            {
                Vector3 a=filter.transform.TransformPoint(vertices[triangles[index]]),b=filter.transform.TransformPoint(vertices[triangles[index+1]]),c=filter.transform.TransformPoint(vertices[triangles[index+2]]);
                if(Mathf.Abs(a.y-hall.max.y)>.0001f || Mathf.Abs(b.y-hall.max.y)>.0001f || Mathf.Abs(c.y-hall.max.y)>.0001f || Vector3.Cross(b-a,c-a).y<=0f) continue;
                var polygon=new List<Vector2>{new Vector2(a.x,a.z),new Vector2(b.x,b.z),new Vector2(c.x,c.z)};
                polygon=Clip(polygon,0,hall.min.x,true); polygon=Clip(polygon,0,hall.max.x,false);
                polygon=Clip(polygon,1,hall.min.z,true); polygon=Clip(polygon,1,hall.max.z,false);
                float twice=0f;
                for(int point=0;point<polygon.Count;point++) { Vector2 p=polygon[point],q=polygon[(point+1)%polygon.Count]; twice+=p.x*q.y-q.x*p.y; }
                area+=Mathf.Abs(twice)*.5f;
            }
            return area;
        }

        private static List<Vector2> Clip(List<Vector2> polygon,int axis,float edge,bool above)
        {
            var result=new List<Vector2>();
            for(int index=0;index<polygon.Count;index++)
            {
                Vector2 start=polygon[index],end=polygon[(index+1)%polygon.Count];
                bool startInside=above?start[axis]>=edge:start[axis]<=edge,endInside=above?end[axis]>=edge:end[axis]<=edge;
                if(startInside) result.Add(start);
                if(startInside!=endInside) result.Add(Vector2.Lerp(start,end,(edge-start[axis])/(end[axis]-start[axis])));
            }
            return result;
        }
    }
}
