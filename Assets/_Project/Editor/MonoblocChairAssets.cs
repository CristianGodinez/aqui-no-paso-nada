using UnityEditor;

namespace AquiNoPasoNada.Editor
{
    public static class MonoblocChairAssets
    {
        public const string MeshPath = "Assets/_Project/Art/Furniture/SillaMonobloque.asset";
        public const string MaterialPath = MeshyChairAssets.MaterialPath;
        public const string PrefabPath = MeshyChairAssets.PrefabPath;

        [MenuItem("Aqui No Paso Nada/Hito 4B.5/Actualizar sillas monobloque de la quinta")]
        public static void UpdateQuinta() => LevelTwoChairCorrection.UpdateOfficialScene();
        public static void UpdateForBatch() => LevelTwoChairCorrection.UpdateForBatch();
        public static bool ApplyToLoadedScene() => LevelTwoChairCorrection.ApplyToLoadedScene();
    }
}
