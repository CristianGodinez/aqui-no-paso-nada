using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.Saving
{
    [Serializable]
    public sealed class MissionCheckpoint
    {
        public const int CurrentVersion=1;
        public int version=CurrentVersion;
        public string contractId;
        public string scenePath;
        public string signature;
        public string savedUtc;
        public bool reset;
        public bool completed;
        public int trashTotal,stainTotal,furnitureTotal;
        public PlayerCheckpoint player=new PlayerCheckpoint();
        public List<string> trash=new List<string>();
        public List<string> extras=new List<string>();
        public List<StainCheckpoint> stains=new List<StainCheckpoint>();
        public List<FurnitureCheckpoint> furniture=new List<FurnitureCheckpoint>();
    }

    [Serializable]
    public sealed class PlayerCheckpoint
    {
        public Vector3 position;
        public Quaternion rotation=Quaternion.identity;
        public float pitch;
        public float height;
        public Quaternion cameraRotation=Quaternion.identity;
        public bool crouching;
        public int tool;
        public string carriedId;
    }

    [Serializable]
    public sealed class StainCheckpoint
    {
        public string id;
        public int resolution;
        public bool completed;
        public float progress;
        public string mask;
        [NonSerialized] public float[] density;
    }

    [Serializable]
    public sealed class FurnitureCheckpoint
    {
        public string id;
        public int state;
        public Vector3 position;
        public Quaternion rotation=Quaternion.identity;
        public Vector3 scale=Vector3.one;
        public Vector3 pickupPosition;
        public Quaternion pickupRotation=Quaternion.identity;
        public Vector3 destinationPosition;
        public Quaternion destinationRotation=Quaternion.identity;
        public bool hasBody;
        public Vector3 velocity;
        public Vector3 angularVelocity;
        public bool sleeping;
        public Vector3 recoveryPosition;
        public Quaternion recoveryRotation=Quaternion.identity;
        public float floor;
    }

    public enum CheckpointStatus { None,Ready,Recovered,Invalid,Future }

    public sealed class CheckpointLoad
    {
        public CheckpointStatus Status { get; }
        public MissionCheckpoint Data { get; }
        public string Message { get; }
        public bool HasProgress=>Data!=null && !Data.reset;
        public bool CanContinue=>Status==CheckpointStatus.Ready || Status==CheckpointStatus.Recovered || Status==CheckpointStatus.None;
        public CheckpointLoad(CheckpointStatus status,MissionCheckpoint data,string message="") { Status=status; Data=data; Message=message; }
    }
}
