#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class Hito5CSensationTests
    {
        [UnityTest]
        public IEnumerator CapturePresentationAfterCleanup()
        {
            const string output = "C:/Proyectos/AquiNoPasoNada/Documentation/Verification/PresentationCleanup/";
            Directory.CreateDirectory(output);
            if (contract == "contrato-01")
            {
                Teleport(new Vector3(-1.2f, .035f, 2.4f));
                camera.transform.LookAt(new Vector3(-2.65f, 1.65f, 4.65f));
                yield return null;
                Capture("PresentacionPared");
                File.Copy(Evidence + contract + "_PresentacionPared.png", output + contract + "-pared.png", true);
            }
            Transform car = Object.FindObjectsByType<Transform>().FirstOrDefault(item => item.name == "Vocho_Visual" || item.name == "Vocho");
            Assert.That(car, Is.Not.Null);
            Bounds bounds = car.GetComponentInChildren<Renderer>().bounds;
            Vector3 foot = bounds.center + new Vector3(4.3f, 0f, 3.8f);
            foot.y = bounds.min.y + .04f;
            Teleport(foot);
            camera.transform.LookAt(bounds.center);
            yield return null;
            Capture("PresentacionVocho");
            File.Copy(Evidence + contract + "_PresentacionVocho.png", output + contract + "-vocho.png", true);
        }

        [UnityTest]
        public IEnumerator UploadedCompletionSoundPlaysOnceForCleaningAndPlacementAndStaysSilentAfterRestore()
        {
            AudioClip clip = Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas").furniturePlaced;
            Assert.That(clip.name, Is.EqualTo("TareaCompletada_Usuario"));
            Assert.That(clip.LoadAudioData(), Is.True);
            yield return null;
            var samples = new float[clip.samples * clip.channels];
            Assert.That(clip.GetData(samples, 0), Is.True);
            Assert.That(samples.Any(value => Mathf.Abs(value) > .01f), Is.True);
            Assert.That(session.Options.TrySave(new GameOptions { master = .7f, effects = .4f, music = .2f }, player, out _), Is.True);
            foreach (ToolKind kind in new[] { ToolKind.Sponge, ToolKind.Mop })
            {
                yield return Select(kind == ToolKind.Sponge ? 2 : 3);
                var stain = mission.Stains.Items.First(item => item.RequiredTool == kind);
                Assert.That(feedback.CompletionSound, Is.SameAs(clip));
                int before = feedback.Confirmations;
                var brush = ScriptableObject.CreateInstance<ToolDefinition>();
                brush.Configure(kind, "Prueba de finalización", 1f, .12f);
                stain.TryClean(brush, Vector2.one * .5f, .01f);
                Assert.That(stain.IsCompleted, Is.False);
                Assert.That(feedback.Confirmations, Is.EqualTo(before));
                Assert.That(feedback.ConfirmationSource.isPlaying, Is.False);
                brush.Configure(kind, "Prueba de finalización", 500f, 20f);
                for (int pass = 0; pass < 10 && !stain.IsCompleted; pass++) stain.TryClean(brush, Vector2.one * .5f, .2f);
                Object.Destroy(brush);
                Assert.That(stain.IsCompleted, Is.True);
                Assert.That(feedback.Confirmations, Is.EqualTo(before + 1));
                Assert.That(feedback.ConfirmationSource.isPlaying, Is.True);
                Assert.That(stain.TryClean(tools.Selected, Vector2.one * .5f, .1f), Is.False);
                Assert.That(feedback.Confirmations, Is.EqualTo(before + 1));
                yield return Escape();
                Assert.That(feedback.ConfirmationSource.isPlaying, Is.False);
                yield return Escape();
                Assert.That(feedback.ConfirmationSource.isPlaying, Is.False);
            }
            yield return Select(1);
            var placement = Object.FindAnyObjectByType<FurniturePlacementFeedback>();
            Assert.That(placement.Confirmation, Is.SameAs(clip));
            var chair = mission.Furniture.Items.First(item => item.Stack == null);
            Assert.That(chair.Interact(), Is.True);
            ApproachDestination(chair);
            yield return null;
            int placed = placement.Confirmations;
            inputs.Press(keyboard.eKey);
            yield return null;
            inputs.Release(keyboard.eKey);
            yield return null;
            Assert.That(chair.IsPlaced, Is.True);
            Assert.That(placement.Confirmations, Is.EqualTo(placed + 1));
            Assert.That(placement.Source.isPlaying, Is.True);
            yield return Escape();
            Assert.That(placement.Source.isPlaying, Is.False);
            yield return Escape();
            Assert.That(placement.Source.isPlaying, Is.False);
            Assert.That(polish.Pickup.Confirmations, Is.Zero);
            string signature = session.ActiveMission.World.Signature;
            Assert.That(session.SaveCurrentMission(), Is.True);
            Assert.That(session.ReturnHome(), Is.True);
            yield return null;
            yield return null;
            Assert.That(session.StartContract(contract), Is.True);
            yield return null;
            yield return null;
            yield return null;
            Bind();
            Assert.That(session.ActiveMission.World.Signature, Is.EqualTo(signature));
            Assert.That(feedback.Confirmations, Is.Zero);
            Assert.That(feedback.ConfirmationSource.isPlaying, Is.False);
            Assert.That(Object.FindAnyObjectByType<FurniturePlacementFeedback>().Confirmations, Is.Zero);
            Assert.That(Object.FindAnyObjectByType<FurniturePlacementFeedback>().Source.isPlaying, Is.False);
            Directory.CreateDirectory("C:/Proyectos/AquiNoPasoNada/Documentation/Verification/PresentationCleanup");
            File.WriteAllText("C:/Proyectos/AquiNoPasoNada/Documentation/Verification/PresentationCleanup/" + contract + "-audio.txt",
                "Clip importado no silencioso; esponja y trapeador: una confirmación al completar; colocación con E: una confirmación; pausa detiene audio; continuar y restaurar no reproducen tareas anteriores; firma de checkpoint conservada.");
        }
    }
}
#endif
