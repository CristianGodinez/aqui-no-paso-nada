using UnityEngine;

namespace AquiNoPasoNada.UI
{
    public sealed class TitleAmbientMotion:MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private Transform[] trees;
        [SerializeField] private Light[] bulbs;
        private Vector3 position;
        private Quaternion rotation;
        private Quaternion[] treeRotations;
        private float[] intensities;
        private float clock;
        public void Configure(Camera camera,Transform[] vegetation,Light[] lights) { view=camera; trees=vegetation; bulbs=lights; }
        private void Start()
        {
            position=view.transform.position; rotation=view.transform.rotation;
            treeRotations=new Quaternion[trees.Length]; for(int index=0;index<trees.Length;index++) treeRotations[index]=trees[index].localRotation;
            intensities=new float[bulbs.Length]; for(int index=0;index<bulbs.Length;index++) intensities[index]=bulbs[index].intensity;
        }
        private void Update()
        {
            clock+=Time.unscaledDeltaTime;
            if(view!=null) { view.transform.position=position+new Vector3(Mathf.Sin(clock*.085f)*.09f,Mathf.Sin(clock*.11f)*.018f,0f); view.transform.rotation=rotation*Quaternion.Euler(Mathf.Sin(clock*.08f)*.12f,Mathf.Sin(clock*.07f)*.28f,0f); }
            for(int index=0;index<trees.Length;index++) if(trees[index]!=null) trees[index].localRotation=treeRotations[index]*Quaternion.Euler(0f,0f,Mathf.Sin(clock*.42f+index)*.22f);
            for(int index=0;index<bulbs.Length;index++) if(bulbs[index]!=null) bulbs[index].intensity=intensities[index]*(.95f+Mathf.Sin(clock*.7f+index*1.7f)*.05f);
        }
    }
}
