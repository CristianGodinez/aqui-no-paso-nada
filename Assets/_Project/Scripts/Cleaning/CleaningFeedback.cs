using UnityEngine;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Tools;

namespace AquiNoPasoNada.Cleaning
{
    [DisallowMultipleComponent]
    public sealed class CleaningFeedback : MonoBehaviour
    {
        [SerializeField] private ToolCleaningController cleaning;
        [SerializeField] private StainCounter counter;
        [SerializeField] private AudioSource loopSource;
        [SerializeField] private AudioSource confirmationSource;
        [SerializeField] private ParticleSystem contactParticles;
        private MissionManager mission;
        private AudioClip completionOverride;
        private bool contactActive;
        private float stopLoopAt;
        public int LoopStarts { get; private set; }
        public AudioClip CompletionSound=>completionOverride!=null?completionOverride:cleaning!=null?cleaning.Inventory.Selected?.CompletionSound:null;
        public AudioSource LoopSource=>loopSource;
        public AudioSource ConfirmationSource=>confirmationSource;
        public ParticleSystem ContactParticles=>contactParticles;
        public int Confirmations { get; private set; }
        public void SetPolish(MissionManager manager,ToolResponseSettings settings=null)
        {
            completionOverride=settings!=null?settings.taskCompleted:null;
            mission=manager; mission.Activity.Changed+=ActivityChanged;
            StopFeedback();
        }
        private void ActivityChanged()
        {
            if(!mission.Activity.CanUseTools || mission.IsRestoring)
            {
                StopFeedback(); confirmationSource.Stop(); contactParticles.Clear();
            }
        }

        public void Configure(ToolCleaningController controller, StainCounter stainCounter, AudioSource loop,
            AudioSource confirmation, ParticleSystem particles)
        {
            cleaning = controller;
            counter = stainCounter;
            loopSource = loop;
            confirmationSource = confirmation;
            contactParticles = particles;
        }

        private void OnEnable()
        {
            if (cleaning == null || counter == null || loopSource == null || confirmationSource == null || contactParticles == null)
            {
                Debug.LogError("CleaningFeedback tiene referencias sin asignar.", this);
                enabled = false;
                return;
            }
            cleaning.ContactChanged += UpdateContact;
            counter.StainCompleted += ConfirmCompletion;
        }

        private void OnDisable()
        {
            if (cleaning != null)
                cleaning.ContactChanged -= UpdateContact;
            if (counter != null)
                counter.StainCompleted -= ConfirmCompletion;
            StopFeedback();
            if(confirmationSource!=null) confirmationSource.Stop();
            if(contactParticles!=null) contactParticles.Clear();
        }

        private void UpdateContact(bool active, Vector3 position, Vector3 normal)
        {
            if (mission!=null && (!mission.Activity.CanUseTools || mission.IsRestoring))
            {
                StopFeedback();
                return;
            }
            if(!active)
            {
                if(contactActive) { contactActive=false; stopLoopAt=Time.time+.04f; }
                if(contactParticles.isPlaying) contactParticles.Stop(true,ParticleSystemStopBehavior.StopEmitting);
                return;
            }
            contactActive=true; stopLoopAt=0f;
            transform.position = position + normal * 0.015f;
            transform.rotation = Quaternion.LookRotation(normal);
            var main=contactParticles.main;
            bool mop=cleaning.Inventory.Selected?.Kind==ToolKind.Mop;
            main.startSize=mop?.022f:.015f; main.startSpeed=mop?.06f:.04f; main.startLifetime=.18f;
            var emission=contactParticles.emission; emission.rateOverTime=mop?12f:16f;
            AudioClip clip = cleaning.Inventory.Selected != null ? cleaning.Inventory.Selected.CleaningLoop : null;
            if (loopSource.clip != clip)
            {
                loopSource.Stop();
                loopSource.clip = clip;
            }
            if (clip != null && !loopSource.isPlaying)
            {
                LoopStarts++;
                loopSource.loop=true;
                loopSource.pitch=.98f+Mathf.Repeat(LoopStarts*.013f,.04f);
                loopSource.timeSamples=Mathf.FloorToInt(Mathf.Repeat(LoopStarts*.381966f,1f)*Mathf.Max(1,clip.samples-1));
                loopSource.Play();
            }
            if (!contactParticles.isPlaying)
                contactParticles.Play();
        }

        private void ConfirmCompletion(CleanableStain stain)
        {
            if(mission!=null && (mission.IsRestoring || mission.Activity.IsPaused)) return;
            StopFeedback(); Confirmations++;
            Vector3 point=cleaning.FocusedStain==stain?cleaning.ContactPoint:stain.transform.position;
            Vector3 normal=cleaning.FocusedStain==stain?cleaning.ContactNormal:-stain.transform.forward;
            contactParticles.Emit(new ParticleSystem.EmitParams{position=point+normal*.025f,startColor=new Color(.94f,1f,.78f,.85f),startSize=.025f,startLifetime=.3f},8);
            AudioClip clip = CompletionSound;
            if (clip != null)
                confirmationSource.PlayOneShot(clip);
        }

        private void StopFeedback()
        {
            contactActive=false; stopLoopAt=0f;
            if (loopSource != null)
                loopSource.Stop();
            if (contactParticles != null && contactParticles.isPlaying)
                contactParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
        private void Update()
        {
            if(!contactActive && stopLoopAt>0f && Time.time>=stopLoopAt) { if(loopSource!=null) loopSource.Stop(); stopLoopAt=0f; }
        }
        private void OnDestroy() { if(mission!=null) mission.Activity.Changed-=ActivityChanged; }
    }
}
