using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Missions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class ObjectiveHighlightTests
    {
        [Test]
        public void PulseLastsThreeSecondsAndCanBeReusedEightSecondsAfterActivation()
        {
            var pulse=new HighlightPulse(3f,8f);
            Assert.That(pulse.IsActive(20d),Is.False); Assert.That(pulse.TryStart(20d),Is.True);
            Assert.That(pulse.IsActive(22.999d),Is.True); Assert.That(pulse.IsActive(23d),Is.False);
            Assert.That(pulse.TryStart(23d),Is.False); Assert.That(pulse.CooldownRemaining(23d),Is.EqualTo(5f));
            Assert.That(pulse.TryStart(27.999d),Is.False); Assert.That(pulse.TryStart(28d),Is.True);
        }
        [Test]
        public void CancellationDoesNotResetCooldownAndReloadedPulseStartsAvailable()
        {
            var pulse=new HighlightPulse(3f,8f); pulse.TryStart(0d); pulse.Cancel();
            Assert.That(pulse.IsActive(1d),Is.False); Assert.That(pulse.TryStart(1d),Is.False);
            Assert.That(new HighlightPulse(3f,8f).TryStart(1d),Is.True);
        }
        [Test]
        public void SharedSettingsUseFourDifferentColorsAndAIncludedUrpMaterial()
        {
            var settings=AssetDatabase.LoadAssetAtPath<ObjectiveHighlightSettings>(ObjectiveHighlightAssets.SettingsPath);
            Assert.That(settings,Is.Not.Null); Assert.That(settings.Duration,Is.EqualTo(3f)); Assert.That(settings.Cooldown,Is.EqualTo(8f));
            Assert.That(settings.OverlayMaterial.shader.name,Is.EqualTo("Universal Render Pipeline/Unlit"));
            Assert.That(settings.OverlayMaterial.GetFloat("_ZWrite"),Is.Zero);
            Assert.That(settings.OverlayMaterial.renderQueue,Is.GreaterThan(3000));
            Assert.That(settings.ColorFor(HighlightKind.Trash),Is.Not.EqualTo(settings.ColorFor(HighlightKind.Stain)));
            Assert.That(settings.ColorFor(HighlightKind.Furniture),Is.Not.EqualTo(settings.ColorFor(HighlightKind.Extra)));
            Assert.That(Resources.Load<ObjectiveHighlightSettings>("Objectives/ResaltadoObjetivos"),Is.EqualTo(settings));
        }
    }
}
