using System;

namespace DoorwayToPlay.Core
{
    /// <summary>One owned Steam game, as returned by GetOwnedGames.</summary>
    [Serializable]
    public class GameInfo
    {
        public int appId;
        public string name;
        public int playtimeMinutes;

        public float PlaytimeHours => playtimeMinutes / 60f;
    }
}
