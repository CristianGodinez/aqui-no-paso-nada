using AquiNoPasoNada.Furniture;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Tests
{
    public sealed class FurnitureHandlingTests
    {
        [Test]
        public void DestinationMaterialIsIncludedAndDrawsThroughGeometryWithoutWritingDepth()
        {
            FurnitureHandlingSettings settings=Resources.Load<FurnitureHandlingSettings>("Furniture/TransporteMuebles");
            Assert.That(settings,Is.Not.Null); Assert.That(settings.DestinationMaterial,Is.Not.Null);
            Assert.That(settings.DestinationMaterial.GetInt("_ZTest"),Is.EqualTo((int)CompareFunction.Always));
            Assert.That(settings.DestinationMaterial.GetInt("_ZWrite"),Is.Zero); Assert.That(settings.DestinationMaterial.renderQueue,Is.GreaterThanOrEqualTo(3000));
        }
        [Test]
        public void SharedPlacementRangeIsThreeMetersWithScreenAssistance()
        {
            FurnitureHandlingSettings settings=Resources.Load<FurnitureHandlingSettings>("Furniture/TransporteMuebles");
            Assert.That(settings.PlacementDistance,Is.EqualTo(3f)); Assert.That(settings.AimPadding,Is.EqualTo(.25f));
            Assert.That(settings.AimScreenMargin,Is.EqualTo(.18f));
        }
        [TestCase(16f/9f)]
        [TestCase(4f/3f)]
        [TestCase(21f/9f)]
        public void NearbyScreenAimWorksAcrossAspectRatiosAndRejectsFarOrBehind(float aspect)
        {
            var cameraObject=new GameObject("Cámara temporal de apuntado"); var destination=new GameObject("Destino temporal");
            try
            {
                Camera camera=cameraObject.AddComponent<Camera>(); camera.aspect=aspect; camera.fieldOfView=60f;
                camera.transform.position=new Vector3(0f,1.62f,0f); destination.transform.position=new Vector3(0f,0f,3f);
                var bounds=new Bounds(Vector3.up*.6f,new Vector3(1.1f,1.5f,1.1f));
                Vector3 center=destination.transform.position+bounds.center;
                camera.transform.LookAt(center+Vector3.right*.9f);
                Assert.That(FurnitureDestinationAim.IsNear(camera,destination.transform,bounds,.12f),Is.True);
                camera.transform.LookAt(center+Vector3.right*3f);
                Assert.That(FurnitureDestinationAim.IsNear(camera,destination.transform,bounds,.12f),Is.False);
                camera.transform.LookAt(camera.transform.position+Vector3.back);
                Assert.That(FurnitureDestinationAim.IsNear(camera,destination.transform,bounds,.12f),Is.False);
            }
            finally { Object.DestroyImmediate(cameraObject); Object.DestroyImmediate(destination); }
        }
    }
}
