using UnityEngine;using System;
namespace BeyondHorizon.Realism {
public static class WorldNoise{public static event Action<Vector3,float> Emitted;public static void Emit(Vector3 position,float loudness)=>Emitted?.Invoke(position,Mathf.Max(0,loudness));}
[Serializable] public sealed class SurfaceAudioSet{public PhysicMaterial surface;public AudioClip[] footsteps;[Range(0,2)] public float volume=1;[Range(0,3)] public float noiseLoudness=1;}
public sealed class SurfaceFootstepController:MonoBehaviour{
[SerializeField] private Transform footProbe;[SerializeField] private float probeDistance=1.5f;[SerializeField] private LayerMask groundMask=~0;[SerializeField] private AudioSource audioSource;[SerializeField] private SurfaceAudioSet[] surfaces;[SerializeField] private AudioClip[] defaultSteps;[SerializeField] private float defaultNoise=1;private int lastClip=-1;
// Call from left/right foot animation events.
public void PlayFootstep(){Vector3 origin=footProbe?footProbe.position:transform.position+Vector3.up*.2f;if(!Physics.Raycast(origin,Vector3.down,out var hit,probeDistance,groundMask,QueryTriggerInteraction.Ignore))return;AudioClip[] clips=defaultSteps;float volume=1,noise=defaultNoise;var material=hit.collider.sharedMaterial;if(surfaces!=null)foreach(var set in surfaces)if(set!=null&&set.surface==material){clips=set.footsteps;volume=set.volume;noise=set.noiseLoudness;break;}
if(clips!=null&&clips.Length>0&&audioSource){int index=clips.Length>1?UnityEngine.Random.Range(0,clips.Length):0;if(clips.Length>1&&index==lastClip)index=(index+1)%clips.Length;lastClip=index;audioSource.PlayOneShot(clips[index],volume);}WorldNoise.Emit(hit.point,noise);}
}}