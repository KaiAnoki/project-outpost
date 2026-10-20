using UnityEngine;
namespace Outpost.Combat
{
    public sealed class CombatAudio : MonoBehaviour
    {
        private AudioSource source;
        private AudioClip rifle,scatter;
        private void Awake()
        {
            source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;source.volume=0.11f;
            rifle=Tone("Original pulse",0.075f,520);scatter=Tone("Original scatter",0.12f,145);
        }
        private static AudioClip Tone(string name,float duration,float frequency)
        {
            const int rate=22050;var samples=new float[Mathf.CeilToInt(rate*duration)];
            for(var i=0;i<samples.Length;i++){var t=(float)i/rate;var envelope=1-(float)i/samples.Length;samples[i]=(Mathf.Sin(2*Mathf.PI*frequency*t)+Mathf.Sin(2*Mathf.PI*frequency*2.1f*t)*0.25f)*envelope*envelope*0.5f;}
            var clip=AudioClip.Create(name,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
        }
        public void Shot(int weapon)=>source.PlayOneShot(weapon==0?rifle:scatter);
        public void Stop()=>source.Stop();
        private void OnDestroy(){if(rifle!=null)Destroy(rifle);if(scatter!=null)Destroy(scatter);}
    }
}
