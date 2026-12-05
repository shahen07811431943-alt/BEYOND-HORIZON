using System;using System.Collections.Generic;using UnityEngine;
namespace BeyondHorizon.Realism {
public enum ObjectiveType{ReachLocation,CollectItem,EliminateTarget,Interact}
[Serializable] public sealed class MissionObjective{public string id;public string description;public ObjectiveType type;public string targetId;[Min(1)] public int requiredAmount=1;[NonSerialized] public int currentAmount;public bool Complete=>currentAmount>=Mathf.Max(1,requiredAmount);}
[Serializable] public sealed class MissionProgressSave{public string missionId;public string[] objectiveIds;public int[] objectiveAmounts;public bool completed;}
[CreateAssetMenu(menuName="Beyond Horizon/Mission",fileName="Mission")]
public sealed class MissionDefinition:ScriptableObject{public string missionId;public string title;[TextArea] public string briefing;public int rewardCredits;public MissionObjective[] objectives;}
public sealed class MissionDirector:MonoBehaviour{
[SerializeField] private MissionDefinition activeMission;
[SerializeField] private bool startStarterMissionOnAwake;
private void Awake(){if(startStarterMissionOnAwake)StartStarterMission();}
public void StartStarterMission(){
var mission=ScriptableObject.CreateInstance<MissionDefinition>();
mission.missionId="first_supply_run";
mission.title="FIRST SUPPLY RUN";
mission.briefing="Collect the nearby supplies to prepare for the journey.";
mission.objectives=new[]{
new MissionObjective{id="wood",description="Collect 3 wood",type=ObjectiveType.CollectItem,targetId="wood",requiredAmount=3},
new MissionObjective{id="berries",description="Collect 2 wild berries",type=ObjectiveType.CollectItem,targetId="berries",requiredAmount=2},
new MissionObjective{id="scrap",description="Collect 2 metal scrap",type=ObjectiveType.CollectItem,targetId="scrap",requiredAmount=2}
};
StartMission(mission);
}public event Action<MissionDefinition> MissionStarted;public event Action<MissionObjective> ObjectiveUpdated;public event Action<MissionDefinition> MissionCompleted;private readonly Dictionary<string,int> progress=new();private string completedMissionId;public MissionDefinition ActiveMission=>activeMission;
public void StartMission(MissionDefinition mission){if(!mission||string.IsNullOrWhiteSpace(mission.missionId))return;activeMission=mission;progress.Clear();if(mission.objectives!=null)foreach(var o in mission.objectives)if(o!=null&&!string.IsNullOrWhiteSpace(o.id)){progress[o.id]=0;o.currentAmount=0;}MissionStarted?.Invoke(activeMission);}
public void ReportProgress(ObjectiveType type,string targetId,int amount=1){if(!activeMission||activeMission.objectives==null||amount<=0)return;foreach(var o in activeMission.objectives){if(o==null||o.type!=type||o.targetId!=targetId||o.Complete)continue;int current=progress.TryGetValue(o.id,out var old)?old:0;current=Mathf.Min(Mathf.Max(1,o.requiredAmount),current+amount);progress[o.id]=current;o.currentAmount=current;ObjectiveUpdated?.Invoke(o);}bool done=true;foreach(var o in activeMission.objectives)if(o!=null&&!o.Complete){done=false;break;}if(done){var completed=activeMission;completedMissionId=completed.missionId;activeMission=null;MissionCompleted?.Invoke(completed);}}
public int GetProgress(string id)=>progress.TryGetValue(id,out var value)?value:0;
public MissionProgressSave ExportProgress(){if(!activeMission||activeMission.objectives==null)return new MissionProgressSave{missionId=completedMissionId??"",completed=!string.IsNullOrEmpty(completedMissionId)};var ids=new List<string>();var amounts=new List<int>();foreach(var o in activeMission.objectives){if(o==null)continue;ids.Add(o.id);amounts.Add(GetProgress(o.id));}return new MissionProgressSave{missionId=activeMission.missionId,objectiveIds=ids.ToArray(),objectiveAmounts=amounts.ToArray(),completed=false};}
public void RestoreProgress(MissionProgressSave saved){if(saved==null||string.IsNullOrEmpty(saved.missionId))return;if(saved.completed){if(activeMission)activeMission=null;completedMissionId=saved.missionId;return;}completedMissionId=null;if(!activeMission||activeMission.missionId!=saved.missionId){if(saved.missionId=="first_supply_run")StartStarterMission();}if(!activeMission||activeMission.missionId!=saved.missionId||activeMission.objectives==null)return;for(int i=0;saved.objectiveIds!=null&&i<saved.objectiveIds.Length;i++){string id=saved.objectiveIds[i];int amount=saved.objectiveAmounts!=null&&i<saved.objectiveAmounts.Length?saved.objectiveAmounts[i]:0;foreach(var o in activeMission.objectives){if(o==null||o.id!=id)continue;int value=Mathf.Clamp(amount,0,Mathf.Max(1,o.requiredAmount));progress[id]=value;o.currentAmount=value;ObjectiveUpdated?.Invoke(o);break;}}}
}}