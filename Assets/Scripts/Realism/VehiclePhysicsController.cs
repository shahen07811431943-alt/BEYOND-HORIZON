using UnityEngine;
namespace BeyondHorizon.Realism {
[RequireComponent(typeof(Rigidbody))]
public sealed class VehiclePhysicsController : MonoBehaviour {
[SerializeField] private WheelCollider[] wheels=new WheelCollider[4];
[SerializeField] private Transform[] wheelMeshes=new Transform[4];
[SerializeField,Min(0f)] private float engineTorque=420f;
[SerializeField,Min(1f)] private float maxEngineRpm=6500f;
[SerializeField] private float[] gearRatios={3.2f,2.1f,1.5f,1.15f,0.9f};
[SerializeField,Min(1f)] private float finalDrive=3.7f;
[SerializeField,Range(0f,1f)] private float frontTorqueShare=0.35f;
[SerializeField] private float maxSteerAngle=30f, serviceBrakeTorque=3200f, handbrakeTorque=5200f;
[SerializeField] private Vector3 centerOfMassOffset=new Vector3(0f,-0.45f,0.05f);
[SerializeField] private float downforce=35f, antiRoll=6500f;
private Rigidbody body; private float throttle,steering,brake; private bool handbrake; private int gear;
public float SpeedKph => body ? body.linearVelocity.magnitude*3.6f : 0f;
public int CurrentGear => gear+1;
private void Awake(){body=GetComponent<Rigidbody>();body.centerOfMass+=centerOfMassOffset;body.interpolation=RigidbodyInterpolation.Interpolate;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;}
public void SetInput(float acceleration,float turn,float braking,bool handbrakePressed){throttle=Mathf.Clamp01(acceleration);steering=Mathf.Clamp(turn,-1f,1f);brake=Mathf.Clamp01(braking);handbrake=handbrakePressed;}
private void FixedUpdate(){
if(wheels==null||wheels.Length<4)return;
float rpm=900f;int count=0;
for(int i=0;i<4;i++)if(wheels[i]&&(i<2?frontTorqueShare>0f:frontTorqueShare<1f)){rpm+=Mathf.Abs(wheels[i].rpm);count++;}
rpm=Mathf.Clamp(rpm/Mathf.Max(1,count),900f,maxEngineRpm);
if(gearRatios==null||gearRatios.Length==0)return;
if(rpm>maxEngineRpm*.88f&&gear<gearRatios.Length-1)gear++;else if(rpm<maxEngineRpm*.30f&&gear>0)gear--;
float torque=engineTorque*throttle*Mathf.Clamp01(1f-rpm/(maxEngineRpm*1.25f))*gearRatios[Mathf.Clamp(gear,0,gearRatios.Length-1)]*finalDrive;
for(int i=0;i<4;i++){var w=wheels[i];if(!w)continue;w.steerAngle=i<2?steering*maxSteerAngle:0f;float share=i<2?frontTorqueShare*.5f:(1f-frontTorqueShare)*.5f;w.motorTorque=torque*share;w.brakeTorque=brake*serviceBrakeTorque+(handbrake&&i>=2?handbrakeTorque:0f);if(i<wheelMeshes.Length&&wheelMeshes[i]){w.GetWorldPose(out var p,out var q);wheelMeshes[i].SetPositionAndRotation(p,q);}}
body.AddForce(-transform.up*(downforce*body.linearVelocity.sqrMagnitude));ApplyAntiRoll(0,1);ApplyAntiRoll(2,3);
}
private void ApplyAntiRoll(int left,int right){if(!wheels[left]||!wheels[right])return;float l=Travel(wheels[left],out var lp),r=Travel(wheels[right],out var rp);float f=(l-r)*antiRoll;if(wheels[left].isGrounded)body.AddForceAtPosition(wheels[left].transform.up*-f,lp);if(wheels[right].isGrounded)body.AddForceAtPosition(wheels[right].transform.up*f,rp);}
private static float Travel(WheelCollider w,out Vector3 p){if(w.GetGroundHit(out var hit)){p=hit.point;return (-w.transform.InverseTransformPoint(hit.point).y-w.radius)/Mathf.Max(.01f,w.suspensionDistance);}p=w.transform.position;return 1f;}
}}