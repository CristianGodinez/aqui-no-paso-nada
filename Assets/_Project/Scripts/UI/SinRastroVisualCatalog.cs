using System;
using AquiNoPasoNada.Missions;
using UnityEngine;

namespace AquiNoPasoNada.UI
{
    [Serializable]
    public sealed class SinRastroContractVisual
    {
        public string identifier;
        public MissionDefinition mission;
        public Texture2D preview;
    }
    public sealed class SinRastroVisualCatalog:ScriptableObject
    {
        [SerializeField] private SinRastroContractVisual[] contracts=Array.Empty<SinRastroContractVisual>();
        public SinRastroContractVisual Find(string id)=>Array.Find(contracts,item=>item.identifier==id);
        public void Configure(SinRastroContractVisual[] items)=>contracts=items??Array.Empty<SinRastroContractVisual>();
    }
}
