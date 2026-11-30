using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using AquiNoPasoNada.Campaign;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static class MissionCheckpointIds
    {
        [MenuItem("Aqui No Paso Nada/Hito 4D/Preparar identificadores persistentes")]
        public static void Install()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Detén Play antes de preparar escenas.");
            for(int index=0;index<UnityEngine.SceneManagement.SceneManager.sceneCount;index++)
                if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(index).isDirty) throw new InvalidOperationException("Guarda tus cambios de escena antes de preparar identificadores.");
            CampaignCatalog catalog=AssetDatabase.LoadAssetAtPath<CampaignCatalog>("Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset");
            string guid=AssetDatabase.AssetPathToGUID("Assets/_Project/Scripts/Cleaning/TrashPickup.cs");
            foreach(ContractDefinition job in catalog.Contracts)
            {
                string source=File.ReadAllText(job.ScenePath); string newline=source.Contains("\r\n")?"\r\n":"\n";
                string[] blocks=Regex.Split(source,"(?=^--- !u!)",RegexOptions.Multiline); bool changed=false;
                for(int index=0;index<blocks.Length;index++)
                {
                    string block=blocks[index]; if(!block.Contains("guid: "+guid)) continue;
                    Match existing=Regex.Match(block,"(?m)^  identifier: ([^\r\n]*)");
                    Match sourceObject=Regex.Match(block,"m_CorrespondingSourceObject: \\{fileID: ([0-9]+), guid: ([a-f0-9]+), type: 3\\}");
                    Match instance=Regex.Match(block,"m_PrefabInstance: \\{fileID: ([0-9]+)\\}");
                    if(sourceObject.Success && instance.Success && instance.Groups[1].Value!="0")
                    {
                        int owner=Array.FindIndex(blocks,value=>Regex.IsMatch(value,"^--- !u!1001 &"+instance.Groups[1].Value+"(?:\\r?\\n| )"));
                        if(owner<0) throw new InvalidOperationException("No se encontró la instancia de un residuo.");
                        string property="    - target: {fileID: "+sourceObject.Groups[1].Value+", guid: "+sourceObject.Groups[2].Value+", type: 3}"+newline+"      propertyPath: identifier";
                        if(!blocks[owner].Contains(property))
                        {
                            string persistent=existing.Success && !string.IsNullOrWhiteSpace(existing.Groups[1].Value)?existing.Groups[1].Value:job.Identifier+"-residuo-"+Guid.NewGuid().ToString("N");
                            blocks[owner]=blocks[owner].Replace("    m_RemovedComponents:",property+newline+"      value: "+persistent+newline+"      objectReference: {fileID: 0}"+newline+"    m_RemovedComponents:");
                            changed=true;
                        }
                        if(existing.Success) { blocks[index]=Regex.Replace(block,"(?m)^  identifier: [^\\r\\n]*\\r?\\n",string.Empty); changed=true; }
                        continue;
                    }
                    if(existing.Success && !string.IsNullOrWhiteSpace(existing.Groups[1].Value)) continue;
                    string id=job.Identifier+"-residuo-"+Guid.NewGuid().ToString("N");
                    blocks[index]=existing.Success?Regex.Replace(block,"(?m)^  identifier: [^\r\n]*","  identifier: "+id):
                        Regex.Replace(block,"(?m)^  m_EditorClassIdentifier:[^\r\n]*",match=>match.Value+newline+"  identifier: "+id);
                    changed=true;
                }
                if(changed) File.WriteAllText(job.ScenePath,string.Concat(blocks),new UTF8Encoding(false));
            }
            AssetDatabase.Refresh();
        }
        public static void InstallForBatch()
        {
            try { Install(); EditorApplication.Exit(0); } catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
    }
}
