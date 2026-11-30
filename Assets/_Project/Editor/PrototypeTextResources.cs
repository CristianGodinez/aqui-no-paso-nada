using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace AquiNoPasoNada.Editor
{
    internal static class PrototypeTextResources
    {
        private const string PackageName = "TMP Essential Resources";
        private static bool importing;

        internal static void EnsureAvailable(Action ready, Action<string> failed)
        {
            if (Resources.Load<TMP_Settings>("TMP Settings") != null)
            {
                ready();
                return;
            }

            if (importing)
            {
                failed("Espera a que termine la importación de TextMeshPro antes de generar otra escena.");
                return;
            }

            PackageInfo package = PackageInfo.FindForAssembly(typeof(TMP_Text).Assembly);
            string resourcePath = Path.Combine(package.resolvedPath, "Package Resources", PackageName + ".unitypackage");
            if (!File.Exists(resourcePath))
            {
                failed("Faltan los recursos esenciales incluidos en el paquete uGUI.");
                return;
            }

            void ClearCallbacks()
            {
                importing = false;
                EditorApplication.update -= MonitorImport;
                AssetDatabase.importPackageFailed -= Failed;
                AssetDatabase.importPackageCancelled -= Cancelled;
            }

            double deadline = EditorApplication.timeSinceStartup + 180d;

            void MonitorImport()
            {
                if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                    return;

                TMP_Settings settings = Resources.Load<TMP_Settings>("TMP Settings");
                if (settings != null && TMP_Settings.defaultFontAsset != null)
                {
                    ClearCallbacks();
                    EditorApplication.delayCall += () => ready();
                }
                else if (EditorApplication.timeSinceStartup > deadline)
                {
                    ClearCallbacks();
                    failed("TextMeshPro no terminó de importarse. Revisa la consola y vuelve a generar la escena.");
                }
            }

            void Failed(string packageName, string error)
            {
                ClearCallbacks();
                failed("No se pudo importar TextMeshPro: " + error);
            }

            void Cancelled(string packageName)
            {
                ClearCallbacks();
                failed("Se canceló la importación de TextMeshPro.");
            }

            importing = true;
            EditorApplication.update += MonitorImport;
            AssetDatabase.importPackageFailed += Failed;
            AssetDatabase.importPackageCancelled += Cancelled;
            try
            {
                UnityEditor.AssetPackage.Package.Import(resourcePath, false);
            }
            catch (Exception exception)
            {
                ClearCallbacks();
                failed(exception.Message);
            }
        }
    }
}
