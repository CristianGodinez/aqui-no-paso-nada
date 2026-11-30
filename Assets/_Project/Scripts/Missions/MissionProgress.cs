using System;
using UnityEngine;

namespace AquiNoPasoNada.Missions
{
    public readonly struct MissionProgress
    {
        public int TrashDone { get; }
        public int TrashTotal { get; }
        public int StainsDone { get; }
        public int StainsTotal { get; }
        public int FurnitureDone { get; }
        public int FurnitureTotal { get; }
        public double Fraction { get; }
        public bool IsComplete => TrashTotal + StainsTotal + FurnitureTotal > 0 &&
            TrashDone == TrashTotal && StainsDone == StainsTotal && FurnitureDone == FurnitureTotal;
        public int DisplayPercent => IsComplete ? 100 : Math.Min(99, (int)Math.Floor(Fraction * 100d));

        public MissionProgress(int trashDone, int trashTotal, int stainsDone, int stainsTotal,
            int furnitureDone, int furnitureTotal, Vector3 weights)
        {
            TrashTotal = Math.Max(0, trashTotal);
            StainsTotal = Math.Max(0, stainsTotal);
            FurnitureTotal = Math.Max(0, furnitureTotal);
            TrashDone = Math.Max(0, Math.Min(trashDone, TrashTotal));
            StainsDone = Math.Max(0, Math.Min(stainsDone, StainsTotal));
            FurnitureDone = Math.Max(0, Math.Min(furnitureDone, FurnitureTotal));
            double trashWeight = TrashTotal > 0 ? Math.Max(0d, weights.x) : 0d;
            double stainWeight = StainsTotal > 0 ? Math.Max(0d, weights.y) : 0d;
            double furnitureWeight = FurnitureTotal > 0 ? Math.Max(0d, weights.z) : 0d;
            double sum = trashWeight + stainWeight + furnitureWeight;
            if (sum <= 0d)
            {
                trashWeight = TrashTotal > 0 ? 1d : 0d;
                stainWeight = StainsTotal > 0 ? 1d : 0d;
                furnitureWeight = FurnitureTotal > 0 ? 1d : 0d;
                sum = trashWeight + stainWeight + furnitureWeight;
            }
            double weighted = (TrashTotal > 0 ? trashWeight * TrashDone / TrashTotal : 0d) +
                (StainsTotal > 0 ? stainWeight * StainsDone / StainsTotal : 0d) +
                (FurnitureTotal > 0 ? furnitureWeight * FurnitureDone / FurnitureTotal : 0d);
            Fraction = sum > 0d ? Math.Max(0d, Math.Min(1d, weighted / sum)) : 0d;
        }
    }
}
