using UnityEngine;
namespace BeyondHorizon.Realism {
[RequireComponent(typeof(Rigidbody),typeof(Collider))]
public sealed class ProjectileBallistics:MonoBehaviour{
[SerializeField] private float muzzleVelocity=260,baseDamage=35,effectiveRange=180,dragCoefficient=.0008f,massKg=.008f,lifetime=8;
[SerializeField] private LayerMask hitMask=~0;private Rigidbody body;private Vector3 origin;private bool launched;
private void Awake(){body=GetComponent<Rigidbody>();body.useGravity=true;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;body.mass=massKg;}
public void Launch(Vector3 direction,float velocityMultiplier=1){origin=transform.position;body.linearVelocity=direction.normalized*muzzleVelocity*Mathf.Max(.1f,velocityMultiplier);launched=true;Destroy(gameObject,lifetime);}
private void FixedUpdate(){if(!launched)return;float speed=body.linearVelocity.magnitude;if(speed>.01f)body.AddForce(-body.linearVelocity.normalized*(dragCoefficient*speed*speed));if(Vector3.Distance(origin,transform.position)>effectiveRange)Destroy(gameObject);}
private void OnCollisionEnter(Collision c){if(!launched||((1<<c.gameObject.layer)&hitMask.value)==0)return;float distance=Vector3.Distance(origin,transform.position);float falloff=Mathf.Lerp(1,.35f,Mathf.Clamp01(distance/effectiveRange));float impact=Mathf.Clamp(body.linearVelocity.magnitude/muzzleVelocity,.15f,1.2f);c.collider.SendMessageUpwards("Damage",baseDamage*falloff*impact,SendMessageOptions.DontRequireReceiver);Destroy(gameObject);}
}}