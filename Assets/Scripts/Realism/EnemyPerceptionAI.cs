using UnityEngine;using UnityEngine.AI;
namespace BeyondHorizon.Realism {
[RequireComponent(typeof(NavMeshAgent))]
public sealed class EnemyPerceptionAI:MonoBehaviour{
[SerializeField] private Transform target;[SerializeField] private Transform[] patrolPoints;[SerializeField] private float viewDistance=28,hearingDistance=12,attackDistance=2,attackCooldown=1.1f,damage=8;
[SerializeField,Range(1,180)] private float viewAngle=105;[SerializeField] private LayerMask obstructionMask=~0;[SerializeField] private Animator animator;
private NavMeshAgent agent;private int patrolIndex;private float nextAttack;private Vector3 lastKnown;private bool searching;
private void Awake(){agent=GetComponent<NavMeshAgent>();}private void OnEnable(){WorldNoise.Emitted+=OnWorldNoise;}private void OnDisable(){WorldNoise.Emitted-=OnWorldNoise;}private void Start(){NextPatrol();}
private void Update(){if(!target||!agent.isOnNavMesh)return;float d=Vector3.Distance(transform.position,target.position);bool sees=d<=viewDistance&&InFov(target.position)&&HasLos(target.position);bool hears=d<=hearingDistance&&target.TryGetComponent<Rigidbody>(out var rb)&&rb.linearVelocity.magnitude>3f;if(sees||hears){lastKnown=target.position;searching=true;}
if(sees){if(d>attackDistance)agent.SetDestination(target.position);else{agent.ResetPath();Vector3 look=target.position-transform.position;look.y=0;if(look.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(look),Time.deltaTime*8);if(Time.time>=nextAttack){nextAttack=Time.time+attackCooldown;target.SendMessage("Damage",damage,SendMessageOptions.DontRequireReceiver);}}}
else if(searching){agent.SetDestination(lastKnown);if(!agent.pathPending&&agent.remainingDistance<1.2f){searching=false;NextPatrol();}}else if(!agent.pathPending&&agent.remainingDistance<1)NextPatrol();if(animator)animator.SetFloat("Speed",agent.velocity.magnitude);}
private bool InFov(Vector3 p)=>Vector3.Angle(transform.forward,(p-transform.position).normalized)<=viewAngle*.5f;private bool HasLos(Vector3 p){Vector3 o=transform.position+Vector3.up*1.55f;Vector3 v=p+Vector3.up-o;return !Physics.Raycast(o,v.normalized,v.magnitude,obstructionMask,QueryTriggerInteraction.Ignore);}
private void NextPatrol(){if(patrolPoints==null||patrolPoints.Length==0||!agent.isOnNavMesh)return;agent.SetDestination(patrolPoints[patrolIndex].position);patrolIndex=(patrolIndex+1)%patrolPoints.Length;}
private void OnWorldNoise(Vector3 position,float loudness){if(!target)return;if(Vector3.Distance(transform.position,position)<=hearingDistance*Mathf.Max(.1f,loudness)){lastKnown=position;searching=true;}}
public void SetTarget(Transform value){target=value;searching=false;}public void HearNoise(Vector3 position,float loudness)=>OnWorldNoise(position,loudness);
}}