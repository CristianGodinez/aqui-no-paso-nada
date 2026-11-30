using AquiNoPasoNada.Campaign;

namespace AquiNoPasoNada.UI
{
    public static class UpgradePresentation
    {
        private static readonly string[] Names={"Espuma de élite","El terror de los pisos","Tragabasura","Manos de acero","Ojo de halcón"};
        public static string Name(UpgradeBranch branch)=>Names[(int)branch];
        public static string BaseName(UpgradeBranch branch)=>new[]{"Esponja normal","Trapeador normal","Bolsa normal","Sin guantes","Detector básico"}[(int)branch];
        public static string Lines(UpgradeBranch branch,UpgradeDefinition item)
        {
            switch(branch)
            {
                case UpgradeBranch.Sponge:
                case UpgradeBranch.Mop: return $"Velocidad ×{item?.SpeedMultiplier??1f:0.##}\nRadio ×{item?.RadiusMultiplier??1f:0.##}";
                case UpgradeBranch.Bag: return $"Alcance: {item?.PickupRange??2.5f:0.##} m\nGrupos: hasta {item?.PickupCount??1}\nRadio de cadena: {item?.ChainRadius??0f:0.##} m";
                case UpgradeBranch.Gloves: return $"Colocación: {item?.PlacementRange??3f:0.##} m\nMargen de mira: {(item?.AimScreenMargin??.12f)*100f:0} %\nPaso al cargar: ×{item?.CarrySpeed??1f:0.##}";
                default: return $"Duración: {item?.HighlightDuration??3f:0.#} s\nRecarga: {item?.HighlightCooldown??8f:0.#} s\nAlcance: {item?.HighlightDistance??60f:0} m";
            }
        }
        public static string Stats(UpgradeBranch branch,UpgradeDefinition item)
        {
            switch(branch)
            {
                case UpgradeBranch.Sponge:
                case UpgradeBranch.Mop: return $"Velocidad ×{item?.SpeedMultiplier??1f:0.##} · Radio ×{item?.RadiusMultiplier??1f:0.##}";
                case UpgradeBranch.Bag: return $"Alcance {item?.PickupRange??2.5f:0.##} m · Hasta {item?.PickupCount??1} grupos";
                case UpgradeBranch.Gloves: return $"Colocar {item?.PlacementRange??3f:0.##} m · Mira {item?.AimScreenMargin??.12f:0.##} · Paso ×{item?.CarrySpeed??1f:0.##}";
                default: return $"Pulso {item?.HighlightDuration??3f:0.#} s · Recarga {item?.HighlightCooldown??8f:0.#} s · {item?.HighlightDistance??60f:0} m";
            }
        }
    }
}
