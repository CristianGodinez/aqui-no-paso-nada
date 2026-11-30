using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class OpenBagGeometryTests
    {
        [Test] public void MouthHasNoCapAndInteriorHasAnIndependentMaterial()
        {
            GameObject prefab=Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas").openBagModel;
            Assert.That(prefab,Is.Not.Null);
            Mesh mesh=prefab.GetComponent<MeshFilter>().sharedMesh;
            Assert.That(mesh.subMeshCount,Is.EqualTo(2));
            Assert.That(prefab.GetComponentsInChildren<Collider>(),Is.Empty);
            var copy=Object.Instantiate(prefab);
            try
            {
                copy.transform.position=Vector3.one*1000f;
                var collider=copy.AddComponent<MeshCollider>(); collider.sharedMesh=mesh; Physics.SyncTransforms();
                Assert.That(collider.Raycast(new Ray(copy.transform.position+Vector3.up*.05f,Vector3.down),out RaycastHit hit,.8f),Is.True);
                Assert.That(hit.distance,Is.InRange(.53f,.56f),"La mira debe entrar por la boca y alcanzar el fondo interior.");
                Material[] materials=copy.GetComponent<Renderer>().sharedMaterials;
                Assert.That(materials.Length,Is.EqualTo(2));
                Assert.That(materials[1].color.grayscale,Is.LessThan(materials[0].color.grayscale));
            }
            finally { Object.DestroyImmediate(copy); }
        }
    }
}
