import pathlib, sys
ROOT = pathlib.Path(__file__).resolve().parents[1]
required = [
    "Assets/Scripts/Realism/VehiclePhysicsController.cs",
    "Assets/Scripts/Realism/WeatherAndTimeSystem.cs",
    "Assets/Scripts/Realism/SurvivalVitals.cs",
    "Assets/Scripts/Realism/EnemyPerceptionAI.cs",
    "Assets/Scripts/Realism/ProjectileBallistics.cs",
    "Assets/Scripts/Realism/WorldSaveService.cs",
    "Docs/REALISM_ARCHITECTURE.md",
    "Docs/PRODUCTION_ROADMAP.md",
]
failed = False
for rel in required:
    p = ROOT / rel
    if not p.is_file():
        print(f"FAIL missing: {rel}")
        failed = True
        continue
    data = p.read_text(encoding="utf-8")
    if p.suffix == ".cs":
        # Lightweight structural guard only; Unity remains the authoritative compiler.
        if data.count("{") != data.count("}"):
            print(f"FAIL unbalanced braces: {rel}")
            failed = True
        if "using UnityEngine;" not in data:
            print(f"FAIL missing UnityEngine import: {rel}")
            failed = True
    print(("FAIL" if failed else "PASS") + f" present: {rel}")
if failed:
    sys.exit(1)
print("Static source checks passed. This is not a Unity compile or Android build.")
