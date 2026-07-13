using System;
using System.Collections;
using System.Collections.Generic;
using DoorwayToPlay.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace DoorwayToPlay
{
    /// <summary>Fetches the owned-games list from the Steam Web API.</summary>
    public class LibraryFetcher : MonoBehaviour
    {
        const string UrlTemplate =
            "https://api.steampowered.com/IPlayerService/GetOwnedGames/v1/" +
            "?key={0}&steamid={1}&include_appinfo=1&include_played_free_games=1&format=json";

        [Tooltip("Seconds before the request is aborted.")]
        public int timeoutSeconds = 15;

        public IEnumerator Fetch(string apiKey, ulong steamId,
            Action<List<GameInfo>> onSuccess, Action<string> onError)
        {
            string url = string.Format(UrlTemplate, apiKey, steamId);

            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                request.timeout = timeoutSeconds;
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning($"GetOwnedGames failed: {request.result} {request.error}");
                    onError?.Invoke(Messages.CouldNotLoad);
                    yield break;
                }

                ParseResult parsed = OwnedGamesParser.Parse(request.downloadHandler.text);
                switch (parsed.Status)
                {
                    case ParseStatus.Success:
                        onSuccess?.Invoke(parsed.Games);
                        break;
                    case ParseStatus.Empty:
                        // Also the shape Steam returns for private profiles.
                        onError?.Invoke(Messages.NoGames);
                        break;
                    default:
                        onError?.Invoke(Messages.CouldNotLoad);
                        break;
                }
            }
        }
    }
}
