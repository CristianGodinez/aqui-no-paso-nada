using System;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class QuintaObjectivesBuilder
    {
        internal static void Arrange()
        {
            TrashPickup[] trash=UnityEngine.Object.FindObjectsByType<TrashPickup>().OrderBy(item=>item.name).ToArray();
            CleanableStain[] stains=UnityEngine.Object.FindObjectsByType<CleanableStain>().OrderBy(item=>item.Identifier).ToArray();
            CarryableFurniture[] chairs=UnityEngine.Object.FindObjectsByType<CarryableFurniture>().OrderBy(item=>item.Identifier).ToArray();
            BonusPickup[] extras=UnityEngine.Object.FindObjectsByType<BonusPickup>(FindObjectsInactive.Include).OrderBy(item=>item.Identifier).ToArray();
            if(trash.Length!=28 || stains.Length!=12 || chairs.Length!=4 || extras.Length!=5)
                throw new InvalidOperationException("La revisión requiere los objetivos originales completos.");
            Vector3[] trashPositions={
                new Vector3(-6.4f,.89f,-1.1f),new Vector3(-4.8f,.89f,-1.25f),new Vector3(-5.6f,.89f,-.5f),new Vector3(-4.5f,.89f,-.7f),
                new Vector3(-7.5f,.02f,-2.7f),new Vector3(-3f,.02f,-2.6f),new Vector3(-8.5f,.02f,1.7f),new Vector3(-4.5f,.02f,3.7f),
                new Vector3(5.4f,1.06f,8.8f),new Vector3(6.7f,1.06f,8.65f),new Vector3(6.2f,.02f,6.6f),new Vector3(8.6f,.02f,8f),
                new Vector3(2.4f,.02f,7.9f),new Vector3(3.5f,1.05f,6.7f),new Vector3(4.5f,1.05f,6.7f),
                new Vector3(-7.9f,.89f,6.7f),new Vector3(-6.6f,.89f,6.8f),new Vector3(-5.5f,.89f,6.6f),new Vector3(-10.4f,.64f,7.1f),
                new Vector3(-8.8f,.02f,5.3f),new Vector3(-2f,.02f,5.8f),new Vector3(9.1f,.02f,1.3f),new Vector3(-4.2f,.02f,-7.9f),
                new Vector3(7.4f,.02f,-7.1f),new Vector3(10f,.02f,3.9f),new Vector3(8.3f,.02f,4.6f),new Vector3(1.9f,.02f,-6.9f),new Vector3(5.8f,.02f,-3.1f)
            };
            Vector3[] stainPositions={
                new Vector3(-6f,.889f,-1f),new Vector3(-4.8f,.889f,2f),new Vector3(5.9f,1.06f,8.8f),new Vector3(4f,1.04f,6.7f),
                new Vector3(-6.8f,.889f,6.7f),new Vector3(9.5f,1.006f,4.6f),new Vector3(-5.8f,.016f,-3.1f),new Vector3(7.1f,.016f,.3f),
                new Vector3(5.7f,.016f,7f),new Vector3(-3.9f,.016f,4.8f),new Vector3(-3.8f,.016f,-8.6f),new Vector3(5f,.016f,-5.5f)
            };
            for(int i=0;i<trash.Length;i++) trash[i].transform.position=trashPositions[i];
            for(int i=0;i<stains.Length;i++) stains[i].transform.position=stainPositions[i];
            Vector3[] starts={new Vector3(-8.7f,0f,-3.7f),new Vector3(1f,0f,1.1f),new Vector3(8.5f,0f,-4.6f),new Vector3(-8.7f,0f,-6f)};
            Vector3[] targets={new Vector3(-5.5f,0f,-2.35f),new Vector3(-2.5f,0f,2f),new Vector3(-7.8f,0f,5.4f),new Vector3(-5.9f,0f,5.4f)};
            for(int i=0;i<chairs.Length;i++)
            {
                chairs[i].transform.SetPositionAndRotation(starts[i],Quaternion.Euler(0f,i*43f-15f,0f));
                chairs[i].Destination.SetPositionAndRotation(targets[i],Quaternion.Euler(0f,i==1?270f:0f,0f));
            }
            Vector3[] bonusPositions={new Vector3(10f,.535f,-8.4f),new Vector3(-5.6f,.89f,7f),new Vector3(-8.5f,.64f,-.1f),new Vector3(4.7f,1.04f,6.65f),new Vector3(8.6f,1.005f,4.5f)};
            for(int i=0;i<extras.Length;i++) extras[i].transform.position=bonusPositions[i];
        }
    }
}
