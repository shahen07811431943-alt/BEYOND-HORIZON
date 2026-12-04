using UnityEngine;using System;
namespace BeyondHorizon.Realism {
[Serializable] public struct SurvivalSnapshot{public float health,hunger,thirst,stamina,bodyTemperature;}
public sealed class SurvivalVitals:MonoBehaviour{
[SerializeField,Range(0,100)] private float health=100,hunger=100,thirst=100,stamina=100;[SerializeField] private float bodyTemperature=37;
[SerializeField] private float hungerLossPerMinute=.65f,thirstLossPerMinute=1.1f,staminaRecoveryPerSecond=12,criticalTemperatureDamagePerSecond=1.5f;
public float Health=>health;public float Hunger=>hunger;public float Thirst=>thirst;public float Stamina=>stamina;public float BodyTemperature=>bodyTemperature;
public event Action<SurvivalSnapshot> Changed;private float notifyTimer;
private void Update(){hunger=Mathf.Max(0,hunger-hungerLossPerMinute*Time.deltaTime/60f);thirst=Mathf.Max(0,thirst-thirstLossPerMinute*Time.deltaTime/60f);
if(hunger>10&&thirst>10)health=Mathf.Min(100,health+.025f*Time.deltaTime);if(hunger<=0||thirst<=0)health=Mathf.Max(0,health-(thirst<=0?.45f:.2f)*Time.deltaTime);
if(bodyTemperature<35||bodyTemperature>39)health=Mathf.Max(0,health-criticalTemperatureDamagePerSecond*Time.deltaTime);
stamina=Mathf.MoveTowards(stamina,100,staminaRecoveryPerSecond*Time.deltaTime);notifyTimer+=Time.deltaTime;if(notifyTimer>=.25f){notifyTimer=0;Changed?.Invoke(GetSnapshot());}}
public bool TryUseStamina(float amount){if(amount<=0||stamina<amount)return false;stamina-=amount;return true;}
public void Eat(float amount)=>hunger=Mathf.Clamp(hunger+Mathf.Max(0,amount),0,100);public void Drink(float amount)=>thirst=Mathf.Clamp(thirst+Mathf.Max(0,amount),0,100);
public void Heal(float amount)=>health=Mathf.Clamp(health+Mathf.Max(0,amount),0,100);public void Damage(float amount)=>health=Mathf.Clamp(health-Mathf.Max(0,amount),0,100);
public void SetBodyTemperature(float celsius)=>bodyTemperature=Mathf.Clamp(celsius,25,43);
public SurvivalSnapshot GetSnapshot()=>new SurvivalSnapshot{health=health,hunger=hunger,thirst=thirst,stamina=stamina,bodyTemperature=bodyTemperature};
public void Restore(SurvivalSnapshot s){health=Mathf.Clamp(s.health,0,100);hunger=Mathf.Clamp(s.hunger,0,100);thirst=Mathf.Clamp(s.thirst,0,100);stamina=Mathf.Clamp(s.stamina,0,100);bodyTemperature=Mathf.Clamp(s.bodyTemperature,25,43);Changed?.Invoke(GetSnapshot());}
}}