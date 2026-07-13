using System.Collections.Generic;

namespace DoorwayToPlay.Core
{
    /// <summary>
    /// Holds the fetched library between scenes. A door may only launch an
    /// appId that exists here (spec V3).
    /// </summary>
    public static class GameLibrary
    {
        static readonly List<GameInfo> games = new List<GameInfo>();
        static readonly HashSet<int> ownedIds = new HashSet<int>();

        public static IReadOnlyList<GameInfo> Games => games;
        public static ulong SteamId { get; set; }

        public static void SetGames(IEnumerable<GameInfo> list)
        {
            games.Clear();
            ownedIds.Clear();
            if (list == null)
                return;
            foreach (var g in list)
            {
                if (g == null)
                    continue;
                games.Add(g);
                ownedIds.Add(g.appId);
            }
        }

        public static void Clear()
        {
            games.Clear();
            ownedIds.Clear();
            SteamId = 0;
        }

        public static bool Owns(int appId) => ownedIds.Contains(appId);
    }
}
