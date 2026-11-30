using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public sealed class TitleValidationShaderStripper:IPreprocessShaders
    {
        private static readonly string[] BakedKeywords={"LIGHTMAP_ON","DYNAMICLIGHTMAP_ON","DIRLIGHTMAP_COMBINED","LIGHTMAP_SHADOW_MIXING","SHADOWS_SHADOWMASK","PROBE_VOLUMES_L1","PROBE_VOLUMES_L2"};
        public int callbackOrder=>1000;
        public void OnProcessShader(Shader shader,ShaderSnippetData snippet,IList<ShaderCompilerData> variants)
        {
            if(!TitleSceneBuilder.ValidationBuildActive) return;
            for(int i=variants.Count-1;i>=0;i--)
            foreach(string name in BakedKeywords)
                if(variants[i].shaderKeywordSet.IsEnabled(new ShaderKeyword(name))) {variants.RemoveAt(i); break;}
        }
    }
}
