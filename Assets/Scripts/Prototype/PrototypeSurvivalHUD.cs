using UnityEngine;
using BeyondHorizon.Realism;

namespace BeyondHorizon
{
    /// <summary>On-screen prototype status and local save controls. UI is intentionally temporary.</summary>
    // All save data stays under Application.persistentDataPath; no remote services are used.
    public sealed class PrototypeSurvivalHUD : MonoBehaviour
    {
        public SurvivalVitals vitals;
        public WorldSaveService saveService;
        public PlayerResourceInventory inventory;
        public MissionDirector missions;
        private string notice = "OFFLINE WORLD READY";
        private float noticeUntil;

        private void OnGUI()
        {
            GUIStyle label = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            GUIStyle small = new GUIStyle(label) { fontSize = 14 };
            GUI.Label(new Rect(18, 48, 330, 24), "SURVIVAL STATUS", label);
            if (vitals)
            {
                DrawBar(18, 76, "HEALTH", vitals.Health, new Color(0.75f, 0.18f, 0.16f));
                DrawBar(18, 104, "HUNGER", vitals.Hunger, new Color(0.78f, 0.55f, 0.16f));
                DrawBar(18, 132, "THIRST", vitals.Thirst, new Color(0.18f, 0.48f, 0.82f));
                DrawBar(18, 160, "STAMINA", vitals.Stamina, new Color(0.22f, 0.68f, 0.35f));
                GUI.Label(new Rect(18, 188, 260, 22), "BODY TEMP  " + vitals.BodyTemperature.ToString("0.0") + " C", small);
            }
            if (inventory)
            {
                GUI.Label(new Rect(18, 298, 360, 22), "BACKPACK  " + inventory.UsedCapacity + "/24", label);
                GUI.Label(new Rect(18, 322, 430, 44), "WOOD " + inventory.GetAmount("wood") + "   BERRIES " + inventory.GetAmount("berries") + "   SCRAP " + inventory.GetAmount("scrap"), small);
            }
            if (missions && missions.ActiveMission)
            {
                GUI.Label(new Rect(18, 370, 430, 24), missions.ActiveMission.title, label);
                GUI.Label(new Rect(18, 394, 520, 22), missions.ActiveMission.briefing, small);
                float y = 418;
                foreach (var objective in missions.ActiveMission.objectives)
                {
                    if (objective == null) continue;
                    string status = objective.currentAmount + "/" + objective.requiredAmount;
                    GUI.Label(new Rect(18, y, 520, 22), (objective.Complete ? "[DONE] " : "[ ] ") + objective.description + "  " + status, small);
                    y += 22;
                }
            }
            else if (missions)
                GUI.Label(new Rect(18, 370, 430, 24), "MISSION COMPLETE", label);
            if (GUI.Button(new Rect(18, 220, 116, 42), "SAVE", GUI.skin.button))
            {
                if (saveService) { saveService.Save(); SetNotice("LOCAL SAVE WRITTEN"); }
                else SetNotice("SAVE SYSTEM NOT LINKED");
            }
            if (GUI.Button(new Rect(142, 220, 116, 42), "LOAD", GUI.skin.button))
            {
                if (saveService && saveService.Load()) SetNotice("LOCAL SAVE LOADED");
                else SetNotice("NO VALID LOCAL SAVE");
            }
            if (Time.unscaledTime < noticeUntil)
                GUI.Label(new Rect(18, 270, 420, 26), notice, label);
            GUI.Label(new Rect(18, Screen.height - 28, 520, 22), "PROTOTYPE BUILD  |  LOCAL SAVE  |  NO NETWORK", small);
        }

        private static void DrawBar(float x, float y, string title, float value, Color color)
        {
            GUIStyle label = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold };
            label.normal.textColor = Color.white;
            GUI.Label(new Rect(x, y, 78, 22), title, label);
            Rect background = new Rect(x + 82, y + 3, 160, 15);
            GUI.DrawTexture(background, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 1, new Color(0, 0, 0, .72f), 0, 0);
            Rect fill = new Rect(background.x + 2, background.y + 2, 156 * Mathf.Clamp01(value / 100f), 11);
            GUI.DrawTexture(fill, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 1, color, 0, 0);
            GUI.Label(new Rect(x + 248, y, 48, 22), Mathf.RoundToInt(value) + "%", label);
        }

        private void SetNotice(string value)
        {
            notice = value;
            noticeUntil = Time.unscaledTime + 3f;
        }
    }
}
