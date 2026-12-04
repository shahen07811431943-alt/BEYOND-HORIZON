using UnityEngine;
namespace BeyondHorizon.Realism {
public sealed class WeatherAndTimeSystem:MonoBehaviour {
public enum Weather{Clear,Cloudy,Rain,Storm,Fog}
[SerializeField] private Light sun;[SerializeField] private ParticleSystem rainParticles;[SerializeField] private AudioSource weatherAudio;
[SerializeField,Range(0f,24f)] private float timeOfDay=9f;[SerializeField] private float dayLengthMinutes=40f;
[SerializeField] private Weather currentWeather=Weather.Clear;[SerializeField] private Gradient ambientColor;
[SerializeField] private AnimationCurve sunIntensity=AnimationCurve.EaseInOut(0,0,.25f,1);
[SerializeField] private float clearFogDensity=.001f,rainFogDensity=.012f,stormWind=18f;
public float TimeOfDay=>timeOfDay;public Weather CurrentWeather=>currentWeather;public float WindStrength{get;private set;}
private void Update(){
if(dayLengthMinutes>0)timeOfDay=Mathf.Repeat(timeOfDay+Time.deltaTime*24f/(dayLengthMinutes*60f),24f);
float angle=timeOfDay/24f*360f-90f;float daylight=Mathf.Clamp01(Mathf.Sin((timeOfDay-6f)/12f*Mathf.PI));
if(sun){sun.transform.rotation=Quaternion.Euler(angle,170f,0);sun.intensity=sunIntensity.Evaluate(daylight)*(currentWeather==Weather.Storm?.35f:currentWeather==Weather.Cloudy?.65f:1f);sun.enabled=daylight>.015f;}
if(ambientColor!=null)RenderSettings.ambientLight=ambientColor.Evaluate(timeOfDay/24f);
bool wet=currentWeather==Weather.Rain||currentWeather==Weather.Storm;RenderSettings.fog=currentWeather==Weather.Fog||wet;RenderSettings.fogDensity=currentWeather==Weather.Fog?rainFogDensity*1.5f:wet?rainFogDensity:clearFogDensity;
WindStrength=currentWeather==Weather.Storm?stormWind:currentWeather==Weather.Rain?stormWind*.35f:currentWeather==Weather.Cloudy?2f:.5f;
if(rainParticles){var e=rainParticles.emission;e.enabled=wet;e.rateOverTime=currentWeather==Weather.Storm?1800f:650f;}
if(weatherAudio){bool play=wet;if(play&&!weatherAudio.isPlaying)weatherAudio.Play();if(!play&&weatherAudio.isPlaying)weatherAudio.Stop();weatherAudio.volume=currentWeather==Weather.Storm?.9f:.45f;}
}
public void SetWeather(Weather weather)=>currentWeather=weather;public void SetTime(float hour)=>timeOfDay=Mathf.Repeat(hour,24f);
}}