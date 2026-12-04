using System;using System.Collections.Generic;using UnityEngine;
namespace BeyondHorizon.Realism {
public enum ObjectiveType{ReachLocation,CollectItem,EliminateTarget,Interact}
[Serializable] public sealed class MissionObjective{public string id;public string description;public ObjectiveType type;public string targetId;[Min(1)] public int requiredAmount=1;[NonSerialized] public int currentAmount;public bool Complete=>currentAmount>=Mathf.Max(1,requiredAmount);}
[CreateAssetMenu(menuName="Beyond Horizon/Mission",fileName="Mission")]
public sealed class MissionDefinition:ScriptableObject{public string missionId;public string title;[TextArea] public string briefing;public int rewardCredits;public MissionObjective[] objectives;}
public sealed class MissionDirector:MonoBehaviour{
[SerializeField] private MissionDefinition activeMission;public event Action<MissionDefinition> MissionStarted;public event Action<MissionObjective> ObjectiveUpdated;public event Action<MissionDefinition> MissionCompleted;private readonly Dictionary<string,int> progress=new();public MissionDefinition ActiveMission=>activeMission;
public void StartMission(MissionDefinition mission){if(!mission||string.IsNullOrWhiteSpace(mission.missionId))return;activeMission=mission;progress.Clear();if(mission.objectives!=null)foreach(var o in mission.objectives)if(o!=null&&!string.IsNullOrWhiteSpace(o.id)){progress[o.id]=0;o.currentAmount=0;}MissionStarted?.Invoke(activeMission);}
public void ReportProgress(ObjectiveType type,string targetId,int amount=1){if(!activeMission||activeMission.objectives==null||amount<=0)return;foreach(var o in activeMission.objectives){if(o==null||o.type!=type||o.targetId!=targetId||o.Complete)continue;int current=progress.TryGetValue(o.id,out var old)?old:0;current=Mathf.Min(Mathf.Max(1,o.requiredAmount),current+amount);progress[o.id]=current;o.currentAmount=current;ObjectiveUpdated?.Invoke(o);}bool done=true;foreach(var o in activeMission.objectives)if(o!=null&&!o.Complete){done=false;break;}if(done){var completed=activeMission;activeMission=null;MissionCompleted?.Invoke(completed);}}
public int GetProgress(string id)=>progress.TryGetValue(id,out var value)?value:0;
}}