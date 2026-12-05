import json
import pathlib
import sys

ROOT = pathlib.Path(__file__).resolve().parents[1]
config_path = ROOT / "Assets/Resources/GameModeConfig.json"
code_path = ROOT / "Assets/Scripts/Core/OfflineGameModeSettings.cs"

errors = []
if not config_path.is_file():
    errors.append("missing offline game mode configuration")
else:
    config = json.loads(config_path.read_text(encoding="utf-8"))
    expected = {
        "gameMode": "OfflineSinglePlayer",
        "networkingEnabled": False,
        "cloudSaveEnabled": False,
        "onlineMatchmakingEnabled": False,
        "localSaveEnabled": True,
    }
    for key, value in expected.items():
        if config.get(key) != value:
            errors.append(f"offline profile mismatch: {key} must be {value!r}")
    if int(config.get("maxActiveWorldCells", 0)) < 1:
        errors.append("maxActiveWorldCells must be positive")
    print("CHECKED offline single-player profile")

if not code_path.is_file():
    errors.append("missing OfflineGameModeSettings.cs")
else:
    source = code_path.read_text(encoding="utf-8")
    if source.count("{") != source.count("}"):
        errors.append("unbalanced braces in OfflineGameModeSettings.cs")
    for token in ("OfflineSinglePlayer", "Resources.Load", "JsonUtility.FromJson"):
        if token not in source:
            errors.append("missing expected implementation token: " + token)
    print("CHECKED offline settings loader")

if errors:
    print("\n".join("ERROR " + item for item in errors))
    sys.exit(1)

print("PASS: offline profile and loader validation. This is not a Unity build.")
