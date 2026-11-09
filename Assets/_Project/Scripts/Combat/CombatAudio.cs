
using Outpost.Persistence;
using UnityEngine;
namespace Outpost.Combat
{
    public sealed class CombatAudio : MonoBehaviour
    {
        private AudioSource effects, music, ui;
        private AudioClip rifle, scatter, burst, confirm, ambience;
        private void Awake()
        {
            effects=gameObject.AddComponent<AudioSource>();effects.playOnAwake=false;effects.spatialBlend=0;
            ui=gameObject.AddComponent<AudioSource>();ui.playOnAwake=false;ui.spatialBlend=0;
            music=gameObject.AddComponent<AudioSource>();music.playOnAwake=false;music.spatialBlend=0;
            rifle=Tone("Original pulse",0.075f,520);
            scatter=Tone("Original scatter",0.12f,145);
            burst=Tone("Original burst",0.09f,730);
            confirm=Tone("Original UI confirm",0.15f,860);
            ambience=Tone("Original ambient synth",2f,55);
            music.clip=ambience;music.loop=true;
        }
        private void Update()
        {
            var settings=ProfileStore.Current.Profile.Settings;
            effects.volume=0.12f*settings.EffectsVolume;
            music.volume=0.06f*settings.MusicVolume;
            ui.volume=0.18f*settings.UiVolume;
            if(!music.isPlaying&&Time.timeScale>0&&Application.isFocused)music.Play();
        }
        private static AudioClip Tone(string name,float duration,float frequency)
        {
            const int rate=22050;var samples=new float[Mathf.CeilToInt(rate*duration)];
            for(var i=0;i<samples.Length;i++)
            {
                var t=(float)i/rate;
                var envelope=1-(float)i/samples.Length;
                samples[i]=(Mathf.Sin(2*Mathf.PI*frequency*t)+Mathf.Sin(2*Mathf.PI*frequency*2.1f*t)*0.25f)*envelope*envelope*0.5f;
            }
            var clip=AudioClip.Create(name,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
        }
        public void Shot(WeaponDefinition definition)
        {
            effects.PlayOneShot(definition.Id=="burst-carbine"?burst:
                definition.Id=="scatter-cannon"?scatter:rifle);
        }
        public void UiConfirm()=>ui.PlayOneShot(confirm);
        public void Stop(){effects.Stop();music.Stop();ui.Stop();}
        private void OnDestroy()
        {
            if(rifle!=null)Destroy(rifle);
            if(scatter!=null)Destroy(scatter);
            if(burst!=null)Destroy(burst);
            if(confirm!=null)Destroy(confirm);
            if(ambience!=null)Destroy(ambience);
        }
    }
}
