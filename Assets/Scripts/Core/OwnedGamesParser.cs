using System;
using System.Collections.Generic;
using UnityEngine;

namespace DoorwayToPlay.Core
{
    public enum ParseStatus
    {
        Success,
        Empty,
        Error
    }

    public class ParseResult
    {
        public ParseStatus Status;
        public List<GameInfo> Games;

        public static ParseResult Error() => new ParseResult { Status = ParseStatus.Error };
        public static ParseResult Empty() => new ParseResult { Status = ParseStatus.Empty, Games = new List<GameInfo>() };
    }

    /// <summary>Parses the GetOwnedGames JSON payload into GameInfo list.</summary>
    public static class OwnedGamesParser
    {
        public static ParseResult Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return ParseResult.Error();

            // JsonUtility default-constructs missing nested objects, so a body
            // without a "response" envelope would otherwise be indistinguishable
            // from a genuinely empty library (spec B2).
            if (!json.Contains("\"response\""))
                return ParseResult.Error();

            OwnedGamesEnvelope envelope;
            try
            {
                envelope = JsonUtility.FromJson<OwnedGamesEnvelope>(json);
            }
            catch (Exception)
            {
                return ParseResult.Error();
            }

            if (envelope == null || envelope.response == null)
                return ParseResult.Error();

            // Private profiles return {"response":{}} — no games array at all.
            if (envelope.response.games == null || envelope.response.games.Length == 0)
                return ParseResult.Empty();

            var games = new List<GameInfo>(envelope.response.games.Length);
            foreach (var entry in envelope.response.games)
            {
                games.Add(new GameInfo
                {
                    appId = entry.appid,
                    name = string.IsNullOrEmpty(entry.name) ? $"App {entry.appid}" : entry.name,
                    playtimeMinutes = entry.playtime_forever
                });
            }

            return new ParseResult { Status = ParseStatus.Success, Games = games };
        }
    }
}
