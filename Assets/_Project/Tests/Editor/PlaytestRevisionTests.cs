using System;
using System.Linq;
using System.Reflection;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Saving;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class PlaytestRevisionTests
    {
        [Test] public void MusicIsStreamedAndOriginalSourceIsPreserved()
        {
            var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(PlaytestArtAssets.AudioPath); Assert.That(clip,Is.Not.Null); Assert.That(clip.length,Is.GreaterThan(30f));
            Assert.That(((AudioImporter)AssetImporter.GetAtPath(PlaytestArtAssets.AudioPath)).defaultSampleSettings.loadType,Is.EqualTo(AudioClipLoadType.Streaming));
            using(var hash=System.Security.Cryptography.SHA256.Create()) Assert.That(hash.ComputeHash(System.IO.File.ReadAllBytes(PlaytestArtAssets.AudioPath)),Is.EqualTo(hash.ComputeHash(System.IO.File.ReadAllBytes("C:/Users/crist/Downloads/flowerbed_fields.wav"))));
        }
        [Test] public void AllSalonTrashHasVisibleArtAndCanBeReachedWithoutUpgrades()
        {
            EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath); Physics.SyncTransforms(); var items=UnityEngine.Object.FindObjectsByType<TrashPickup>(); Assert.That(items.Length,Is.EqualTo(143));
            foreach(var item in items)
            {
                Assert.That(item.GetComponentsInChildren<Renderer>().Any(renderer=>renderer.enabled&&renderer.gameObject.activeInHierarchy),Is.True,item.Identifier);
                Assert.That(PlaytestTrashAudit.Inspect(item).accessible,Is.True,item.Identifier);
            }
            System.IO.File.WriteAllText(PlaytestTrashAudit.Evidence+"TrashAudit.json",JsonUtility.ToJson(new PlaytestTrashAudit.Report{items=items.OrderBy(item=>item.Identifier).Select(PlaytestTrashAudit.Inspect).ToArray()},true));
        }
        [Test] public void ConcurrentProgressDefersNextWriteInsteadOfSavingEveryFrame()
        {
            var obj=new GameObject("Checkpoint timing test");
            try
            {
                var runtime=obj.AddComponent<MissionCheckpointRuntime>(); var type=typeof(MissionCheckpointRuntime); const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
                type.GetField("revision",flags).SetValue(runtime,2); type.GetField("capturedRevision",flags).SetValue(runtime,1);
                var outcome=Activator.CreateInstance(type.GetNestedType("WriteOutcome",BindingFlags.NonPublic)); outcome.GetType().GetField("success").SetValue(outcome,true);
                type.GetMethod("ApplyOutcome",flags).Invoke(runtime,new[]{outcome,(object)false});
                Assert.That((double)type.GetField("importantDue",flags).GetValue(runtime),Is.InRange(Time.timeAsDouble+1.4d,Time.timeAsDouble+1.6d));
                type.GetField("capturedRevision",flags).SetValue(runtime,2); type.GetMethod("ApplyOutcome",flags).Invoke(runtime,new[]{outcome,(object)false});
                Assert.That((double)type.GetField("importantDue",flags).GetValue(runtime),Is.EqualTo(double.PositiveInfinity));
            }
            finally { UnityEngine.Object.DestroyImmediate(obj); }
        }
    }
}
