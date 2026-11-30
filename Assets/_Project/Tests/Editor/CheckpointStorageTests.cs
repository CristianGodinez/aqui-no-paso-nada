using System;
using System.IO;
using AquiNoPasoNada.Saving;
using NUnit.Framework;

namespace AquiNoPasoNada.Tests
{
    public sealed class CheckpointStorageTests
    {
        private string directory;
        private CheckpointRepository repository;
        [SetUp]
        public void Setup()
        {
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests",Guid.NewGuid().ToString("N"));
            repository=new CheckpointRepository(Path.Combine(directory,"company.json"),"legacy");
        }
        [TearDown]
        public void Cleanup()
        {
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase) && Directory.Exists(directory)) Directory.Delete(directory,true);
        }
        [Test]
        public void DensityCompressionPreservesEveryFloatExactlyAndRejectsTruncation()
        {
            var mask=new Cleaning.DirtMask(128,7); mask.Brush(new UnityEngine.Vector2(.24f,.72f),UnityEngine.Vector2.one, .21f,.51f);
            float[] original=mask.ExportDensity(); string encoded=CheckpointMaskCodec.Encode(original);
            CollectionAssert.AreEqual(original,CheckpointMaskCodec.Decode(encoded,128));
            Assert.Throws<InvalidDataException>(()=>CheckpointMaskCodec.Decode(Convert.ToBase64String(new byte[]{1,2,3}),128));
            Assert.Throws<InvalidDataException>(()=>CheckpointMaskCodec.Decode(encoded,256));
        }
        [Test]
        public void SeparateContractsRetainTheirOwnCheckpointsAndBackup()
        {
            var first=new MissionCheckpoint{contractId="contrato-01",signature="first"};
            Assert.That(repository.TrySave(first,out _),Is.True);
            Assert.That(repository.TrySave(new MissionCheckpoint{contractId="contrato-02",signature="second"},out _),Is.True);
            first.signature="newer"; Assert.That(repository.TrySave(first,out _),Is.True);
            Assert.That(repository.Load("contrato-01").Data.signature,Is.EqualTo("newer"));
            Assert.That(repository.Load("contrato-02").Data.signature,Is.EqualTo("second"));
            File.WriteAllText(repository.PathFor("contrato-01"),"{incompleto");
            CheckpointLoad recovered=repository.Load("contrato-01"); Assert.That(recovered.Status,Is.EqualTo(CheckpointStatus.Recovered));
            Assert.That(recovered.Data.signature,Is.EqualTo("first"));
        }
        [Test]
        public void FailedWriteKeepsTheLastCheckpointAndFutureVersionIsProtected()
        {
            var checkpoint=new MissionCheckpoint{contractId="contrato-01",signature="safe"}; Assert.That(repository.TrySave(checkpoint,out _),Is.True);
            Directory.CreateDirectory(repository.PathFor("contrato-01")+".tmp"); checkpoint.signature="must-not-commit";
            Assert.That(repository.TrySave(checkpoint,out string message),Is.False); Assert.That(message,Is.Not.Empty);
            Assert.That(repository.Load("contrato-01").Data.signature,Is.EqualTo("safe"));
            Directory.Delete(repository.PathFor("contrato-01")+".tmp");
            checkpoint.version=99; Assert.That(AtomicDataFile.TryWrite(repository.PathFor("contrato-01"),checkpoint,out _),Is.True);
            Assert.That(repository.Load("contrato-01").Status,Is.EqualTo(CheckpointStatus.Future));
            checkpoint.version=1; Assert.That(repository.TrySave(checkpoint,out _),Is.False);
            Assert.That(repository.TryReset("contrato-01",out _),Is.True); Assert.That(repository.Load("contrato-01").HasProgress,Is.False);
        }
    }
}
