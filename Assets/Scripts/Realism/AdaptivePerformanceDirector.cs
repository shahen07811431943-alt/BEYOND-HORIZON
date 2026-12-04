using UnityEngine;
namespace BeyondHorizon.Realism {
public sealed class AdaptivePerformanceDirector:MonoBehaviour {
public enum TargetPlatform{Auto,Mobile,Desktop}
[SerializeField] private TargetPlatform targetPlatform=TargetPlatform.Auto;[SerializeField] private int mobileFrameRate=30,desktopFrameRate=60;[SerializeField] private float sampleInterval=2f,downgradeFps=27f,upgradeFps=48f,decisionCooldown=8f;
[SerializeField] private float[] shadowDistances={25,45,75};[SerializeField] private float[] lodBias={.65f,.9f,1.2f};[SerializeField] private int[] maximumLodLevels={0,1,2};
private float elapsed,fpsSum,cooldown;private int samples,tier=1;private bool isMobile;public int CurrentTier=>tier;public float LastMeasuredFps{get;private set;}
private void Awake(){isMobile=targetPlatform==TargetPlatform.Mobile||(targetPlatform==TargetPlatform.Auto&&Application.isMobilePlatform);Application.targetFrameRate=isMobile?mobileFrameRate:desktopFrameRate;ApplyTier(tier);}
private void Update(){cooldown=Mathf.Max(0,cooldown-Time.unscaledDeltaTime);elapsed+=Time.unscaledDeltaTime;fpsSum+=1f/Mathf.Max(.0001f,Time.unscaledDeltaTime);samples++;if(elapsed<sampleInterval||samples==0)return;LastMeasuredFps=fpsSum/samples;elapsed=0;fpsSum=0;samples=0;if(cooldown>0)return;int next=tier;if(LastMeasuredFps<downgradeFps&&tier>0)next--;else if(LastMeasuredFps>upgradeFps&&tier<2)next++;if(next!=tier){tier=next;ApplyTier(tier);cooldown=decisionCooldown;}}
private void ApplyTier(int value){int i=Mathf.Clamp(value,0,2);if(shadowDistances.Length>0)QualitySettings.shadowDistance=shadowDistances[Mathf.Min(i,shadowDistances.Length-1)];if(lodBias.Length>0)QualitySettings.lodBias=lodBias[Mathf.Min(i,lodBias.Length-1)];if(maximumLodLevels.Length>0)QualitySettings.maximumLODLevel=maximumLodLevels[Mathf.Min(i,maximumLodLevels.Length-1)];QualitySettings.softParticles=i>0;QualitySettings.antiAliasing=isMobile&&i==0?0:(i==2?4:2);}
public void ForceTier(int value){tier=Mathf.Clamp(value,0,2);ApplyTier(tier);}
}}