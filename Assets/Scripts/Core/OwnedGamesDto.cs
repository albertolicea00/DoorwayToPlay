using System;

namespace DoorwayToPlay.Core
{
    // Wire format of IPlayerService/GetOwnedGames/v1. Field names must match the
    // JSON keys exactly for JsonUtility.
    [Serializable]
    public class OwnedGamesEnvelope
    {
        public OwnedGamesResponse response;
    }

    [Serializable]
    public class OwnedGamesResponse
    {
        public int game_count;
        public OwnedGameEntry[] games;
    }

    [Serializable]
    public class OwnedGameEntry
    {
        public int appid;
        public string name;
        public int playtime_forever;
    }
}
