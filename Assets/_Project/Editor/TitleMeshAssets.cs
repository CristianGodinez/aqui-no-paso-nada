using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    internal static class TitleMeshAssets
    {
        private static readonly Dictionary<Mesh,Mesh> cache=new Dictionary<Mesh,Mesh>();
        internal static Mesh Background(Mesh source)
        {
            if(source.vertexCount<50000 || !AssetDatabase.Contains(source)) return source;
            if(cache.TryGetValue(source,out Mesh reduced)) return reduced;
            const string folder="Assets/_Project/Art/Title"; CampaignAssetsBuilder.EnsureFolder(folder);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(source,out string guid,out long identifier);
            string path=folder+"/Fondo_"+guid+"_"+identifier+".asset";
            reduced=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(reduced!=null) { cache[source]=reduced; return reduced; }
            Vector3[] vertices=source.vertices,normals=source.normals; Vector2[] uv=source.uv;
            float cell=Mathf.Max(source.bounds.size.x,source.bounds.size.y,source.bounds.size.z)/85f;
            var cells=new Dictionary<(int,int,int,int,int,int,int,int),int>(); var points=new List<Vector3>(); var directions=new List<Vector3>(); var coordinates=new List<Vector2>(); var counts=new List<int>(); var map=new int[vertices.Length];
            for(int i=0;i<vertices.Length;i++)
            {
                Vector3 v=vertices[i],n=normals.Length==vertices.Length?normals[i]:Vector3.up; Vector2 t=uv.Length==vertices.Length?uv[i]:Vector2.zero;
                var key=(Mathf.RoundToInt(v.x/cell),Mathf.RoundToInt(v.y/cell),Mathf.RoundToInt(v.z/cell),Mathf.RoundToInt(n.x*3f),Mathf.RoundToInt(n.y*3f),Mathf.RoundToInt(n.z*3f),Mathf.RoundToInt(t.x*16f),Mathf.RoundToInt(t.y*16f));
                if(!cells.TryGetValue(key,out int index)) {index=points.Count; cells.Add(key,index); points.Add(Vector3.zero); directions.Add(Vector3.zero); coordinates.Add(Vector2.zero); counts.Add(0);}
                points[index]+=v; directions[index]+=n; coordinates[index]+=t; counts[index]++; map[i]=index;
            }
            for(int i=0;i<points.Count;i++) { points[i]/=counts[i]; coordinates[i]/=counts[i]; directions[i]=directions[i].normalized; }
            reduced=new Mesh{name=source.name+" · fondo cinematográfico",indexFormat=IndexFormat.UInt32}; reduced.SetVertices(points); reduced.SetNormals(directions); reduced.SetUVs(0,coordinates); reduced.subMeshCount=source.subMeshCount;
            for(int sub=0;sub<source.subMeshCount;sub++)
            {
                var output=new List<int>(); int[] input=source.GetTriangles(sub); var seen=new HashSet<(int,int,int)>();
                for(int i=0;i<input.Length;i+=3) {int a=map[input[i]],b=map[input[i+1]],c=map[input[i+2]]; if(a==b || b==c || a==c || !seen.Add((a,b,c))) continue; output.Add(a); output.Add(b); output.Add(c);}
                reduced.SetTriangles(output,sub);
            }
            reduced.RecalculateBounds(); if(uv.Length==vertices.Length) reduced.RecalculateTangents(); AssetDatabase.CreateAsset(reduced,path); cache[source]=reduced;
            Debug.Log("Fondo ligero: "+source.name+" · "+source.triangles.Length/3+" → "+reduced.triangles.Length/3+" triángulos"); return reduced;
        }
    }
}
