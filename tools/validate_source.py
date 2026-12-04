import pathlib
import sys
ROOT = pathlib.Path(__file__).resolve().parents[1]
required = [
"Assets/Scripts/Realism/VehiclePhysicsController.cs",
"Assets/Scripts/Realism/WeatherAndTimeSystem.cs",
"Assets/Scripts/Realism/SurvivalVitals.cs",
"Assets/Scripts/Realism/EnemyPerceptionAI.cs",
"Assets/Scripts/Realism/ProjectileBallistics.cs",
"Assets/Scripts/Realism/WorldSaveService.cs",
"Assets/Scripts/World/WorldStreamingDirector.cs",
"Assets/Scripts/Realism/AdaptivePerformanceDirector.cs",
"Assets/Scripts/Realism/SurfaceAudioAndNoise.cs",
"Assets/Scripts/Realism/ObjectiveMissionSystem.cs",
"Docs/REALISM_ARCHITECTURE.md",
"Docs/PRODUCTION_ROADMAP.md",
"Docs/AAA_QUALITY_AND_ASSET_PIPELINE.md",
"Docs/ART_ASSET_REGISTER.md",
]
errors=[]
for rel in required:
 p=ROOT/rel
 if not p.is_file(): errors.append("missing file: "+rel);continue
 data=p.read_text(encoding="utf-8")
 if p.suffix==".cs":
  if data.count("{")!=data.count("}"):errors.append("unbalanced braces: "+rel)
  if "using UnityEngine;" not in data:errors.append("missing UnityEngine import: "+rel)
 print("CHECKED "+rel)
if errors:
 print("\n".join("ERROR "+e for e in errors));sys.exit(1)
print("PASS: required files and basic C# structure. This is not a Unity compilation.")
