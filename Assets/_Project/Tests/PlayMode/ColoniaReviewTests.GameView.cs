#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class ColoniaReviewTests
    {
        private static void SetGameViewSize(int height)
        {
            int width=height*16/9; Assembly assembly=typeof(EditorWindow).Assembly; const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
            Type sizesType=assembly.GetType("UnityEditor.GameViewSizes"),sizeType=assembly.GetType("UnityEditor.GameViewSize"),kind=assembly.GetType("UnityEditor.GameViewSizeType");
            object sizes=sizesType.BaseType.GetProperty("instance",flags).GetValue(null);
            Type groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType"); object group=sizesType.GetMethod("GetGroup",flags).Invoke(sizes,new[]{Enum.Parse(groupType,"Standalone")});
            int count=(int)group.GetType().GetMethod("GetTotalCount",flags).Invoke(group,null),selected=-1;
            for(int index=0;index<count;index++)
            {
                object size=group.GetType().GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{index});
                if((int)sizeType.GetProperty("width",flags).GetValue(size)==width&&(int)sizeType.GetProperty("height",flags).GetValue(size)==height) { selected=index; break; }
            }
            if(selected<0)
            {
                object size=Activator.CreateInstance(sizeType,flags,null,new object[]{Enum.Parse(kind,"FixedResolution"),width,height,"Colonia HUD "+width+"x"+height},null);
                group.GetType().GetMethod("AddCustomSize",flags).Invoke(group,new[]{size}); selected=count;
            }
            Type gameView=assembly.GetType("UnityEditor.GameView"); EditorWindow window=EditorWindow.GetWindow(gameView);
            gameView.GetProperty("selectedSizeIndex",flags).SetValue(window,selected); window.Repaint();
        }
    }
}
#endif
