using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    internal static class ColoniaBlockWall
    {
        internal static void Create(Transform parent,string name,Vector3 center,float length,float height,float yaw)
        {
            var vertices=new List<Vector3>(); var normals=new List<Vector3>(); var uv=new List<Vector2>(); var indices=new List<int>[4]; for(int index=0;index<4;index++) indices[index]=new List<int>();
            int rows=Mathf.RoundToInt(height/.2f);
            for(int row=0;row<rows;row++)
            {
                float begin=-length*.5f-(row%2)*.2f;
                for(int column=0;begin+column*.4f<length*.5f;column++)
                {
                    float left=Mathf.Max(-length*.5f,begin+column*.4f),right=Mathf.Min(length*.5f,begin+(column+1)*.4f); if(right-left<.02f) continue;
                    AddBox(new Vector3((left+right)*.5f,(row+.5f)*.2f,.0f),new Vector3(right-left-.009f,.19f,.22f),(row*17+column*11)%4);
                }
            }
            var mesh=new Mesh{name=name,indexFormat=IndexFormat.UInt32}; mesh.SetVertices(vertices); mesh.SetNormals(normals); mesh.SetUVs(0,uv); mesh.subMeshCount=4;
            for(int index=0;index<4;index++) mesh.SetTriangles(indices[index],index); mesh.RecalculateBounds(); mesh.RecalculateTangents();
            string folder=ColoniaAssetPipeline.Generated+"/Bardas"; CampaignAssetsBuilder.EnsureFolder(folder); string path=folder+"/"+name+".asset";
            Mesh stored=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(stored==null) { AssetDatabase.CreateAsset(mesh,path); stored=mesh; } else Object.DestroyImmediate(mesh);
            Transform root=RevisionGeometry.Group(name,parent); root.localPosition=center; root.localRotation=Quaternion.Euler(0f,yaw,0f);
            var block=new GameObject("Hiladas de block · 40 x 20 cm"); block.transform.SetParent(root,false); block.AddComponent<MeshFilter>().sharedMesh=stored;
            var materials=new Material[4]; for(int index=0;index<4;index++) materials[index]=ColoniaSurfaceAssets.Paint("Block gris "+index,new Color(.52f+index*.018f,.525f+index*.018f,.51f+index*.018f),.05f,true);
            block.AddComponent<MeshRenderer>().sharedMaterials=materials;
            Material mortar=ColoniaSurfaceAssets.Paint("Mortero claro",new Color(.72f,.72f,.67f),.04f,true),concrete=ColoniaSurfaceAssets.Paint("Castillos de concreto",new Color(.57f,.575f,.54f),.06f,true);
            RevisionGeometry.Box("Juntas de mortero",root,new Vector3(0f,height*.5f,0f),new Vector3(length,height,.174f),mortar,false);
            int sections=Mathf.CeilToInt(length/3.2f);
            for(int index=0;index<=sections;index++) RevisionGeometry.Box("Castillo aparente",root,new Vector3(Mathf.Lerp(-length*.5f,length*.5f,index/(float)sections),height*.5f,0f),new Vector3(.19f,height+.09f,.27f),concrete,false);
            RevisionGeometry.Box("Remate de barda",root,new Vector3(0f,height+.035f,0f),new Vector3(length+.15f,.07f,.27f),concrete,false);
            void AddBox(Vector3 point,Vector3 size,int material)
            {
                Vector3 half=size*.5f;
                for(int face=0;face<6;face++)
                {
                    Vector3 normal=face==0?Vector3.forward:face==1?Vector3.back:face==2?Vector3.right:face==3?Vector3.left:face==4?Vector3.up:Vector3.down;
                    Vector3 tangent=face<2?Vector3.right:face<4?Vector3.back:Vector3.right,bitangent=Vector3.Cross(normal,tangent);
                    int start=vertices.Count;
                    foreach(Vector2 corner in new[]{new Vector2(-1,-1),new Vector2(1,-1),new Vector2(1,1),new Vector2(-1,1)})
                    {
                        Vector3 p=normal+corner.x*tangent+corner.y*bitangent; vertices.Add(point+Vector3.Scale(p,half)); normals.Add(normal); uv.Add((corner+Vector2.one)*.5f);
                    }
                    indices[material].AddRange(new[]{start,start+1,start+2,start,start+2,start+3});
                }
            }
        }
    }
}
