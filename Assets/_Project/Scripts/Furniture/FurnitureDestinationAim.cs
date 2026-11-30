using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    public static class FurnitureDestinationAim
    {
        public static bool IsNear(Camera camera,Transform destination,Bounds localBounds,float screenMargin)
        {
            Vector3 center=destination.position+destination.rotation*localBounds.center;
            if(Vector3.Dot(camera.transform.forward,center-camera.transform.position)<=0f) return false;
            float left=float.PositiveInfinity,right=float.NegativeInfinity,bottom=float.PositiveInfinity,top=float.NegativeInfinity;
            for(int corner=0;corner<8;corner++)
            {
                Vector3 offset=Vector3.Scale(localBounds.extents,new Vector3((corner&1)==0?-1f:1f,(corner&2)==0?-1f:1f,(corner&4)==0?-1f:1f));
                Vector3 projected=camera.WorldToViewportPoint(destination.position+destination.rotation*(localBounds.center+offset));
                if(projected.z<=camera.nearClipPlane) continue;
                left=Mathf.Min(left,projected.x); right=Mathf.Max(right,projected.x);
                bottom=Mathf.Min(bottom,projected.y); top=Mathf.Max(top,projected.y);
            }
            if(float.IsPositiveInfinity(left)) return false;
            float x=Mathf.Max(0f,Mathf.Max(left-.5f,.5f-right))*camera.aspect;
            float y=Mathf.Max(0f,Mathf.Max(bottom-.5f,.5f-top));
            return x*x+y*y<=screenMargin*screenMargin;
        }
    }
}
