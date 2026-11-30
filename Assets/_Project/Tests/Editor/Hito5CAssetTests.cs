using System.Linq;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Tests
{
    public sealed class Hito5CAssetTests
    {
        [Test] public void ResponsesKeepDifferentRhythmsAndDistinctUploadedSounds()
        {
            var settings=Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas");
            Assert.That(settings,Is.Not.Null); Assert.That(settings.spongeFrequency,Is.GreaterThan(settings.mopFrequency));
            Assert.That(settings.mopStroke.x,Is.GreaterThan(settings.spongeStroke.x));
            Assert.That(new[]{settings.pickup,settings.furniturePlaced,settings.furnitureImpact}.Distinct().Count(),Is.EqualTo(3));
            foreach(AudioClip sound in new[]{settings.pickup,settings.furniturePlaced,settings.furnitureImpact})
            {
                Assert.That(sound,Is.Not.Null); Assert.That(sound.length,Is.GreaterThan(0f));
                float[] samples=new float[sound.samples*sound.channels]; Assert.That(sound.GetData(samples,0),Is.True); Assert.That(samples.Any(value=>Mathf.Abs(value)>.01f),Is.True);
            }
        }
        [Test] public void VolumeChannelAppliesEffectsToBothExistingSourcesWithoutCompounding()
        {
            var root=new GameObject("Dos fuentes existentes");
            try
            {
                var a=root.AddComponent<AudioSource>(); a.volume=.3f; var b=root.AddComponent<AudioSource>(); b.volume=.35f;
                var channel=root.AddComponent<AudioVolumeChannel>(); channel.Apply(.4f,.9f); channel.Apply(.4f,.9f);
                Assert.That(a.volume,Is.EqualTo(.12f).Within(.0001f)); Assert.That(b.volume,Is.EqualTo(.14f).Within(.0001f));
                channel.Apply(0f,1f); Assert.That(a.volume+b.volume,Is.Zero);
                channel.Apply(1f,0f); Assert.That(a.volume,Is.EqualTo(.3f)); Assert.That(b.volume,Is.EqualTo(.35f));
            }
            finally { Object.DestroyImmediate(root); }
        }
        [Test] public void ImprovedBodyHasSmoothMeshesAndOnlyShadowRenderers()
        {
            var prefab=Resources.Load<GameObject>("Player/SombraJugador");
            Assert.That(prefab.GetComponent<PlayerShadowBody>().HasValidReferences,Is.True);
            Assert.That(prefab.GetComponentsInChildren<Renderer>().Length,Is.EqualTo(16));
            Assert.That(prefab.GetComponentsInChildren<Renderer>().All(item=>item.shadowCastingMode==ShadowCastingMode.ShadowsOnly),Is.True);
            Assert.That(prefab.GetComponentsInChildren<Collider>(),Is.Empty);
            Assert.That(prefab.transform.Find("Antebrazo izquierdo"),Is.Not.Null); Assert.That(prefab.transform.Find("Mano derecha"),Is.Not.Null);
        }
    }
}
