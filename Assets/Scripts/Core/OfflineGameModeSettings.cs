using System;
using UnityEngine;

namespace BeyondHorizon.Core
{
    [Serializable]
    public sealed class OfflineGameModeSettings
    {
        public string gameMode = "OfflineSinglePlayer";
        public bool networkingEnabled = false;
        public bool cloudSaveEnabled = false;
        public bool onlineMatchmakingEnabled = false;
        public bool localSaveEnabled = true;
        public bool pauseWhenApplicationLosesFocus = true;
        public int worldSeed = 2048;
        public int maxActiveWorldCells = 9;

        public static OfflineGameModeSettings Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("GameModeConfig");
            if (asset == null)
            {
                Debug.LogWarning("GameModeConfig.json not found. Using safe offline defaults.");
                return new OfflineGameModeSettings();
            }

            try
            {
                OfflineGameModeSettings loaded =
                    JsonUtility.FromJson<OfflineGameModeSettings>(asset.text);
                return loaded ?? new OfflineGameModeSettings();
            }
            catch (Exception exception)
            {
                Debug.LogError("Could not parse GameModeConfig.json: " + exception.Message);
                return new OfflineGameModeSettings();
            }
        }

        public bool IsValidOfflineProfile()
        {
            return gameMode == "OfflineSinglePlayer"
                && !networkingEnabled
                && !cloudSaveEnabled
                && !onlineMatchmakingEnabled
                && localSaveEnabled
                && maxActiveWorldCells > 0;
        }
    }
}
