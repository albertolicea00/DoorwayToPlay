using System.Collections.Generic;
using DoorwayToPlay.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DoorwayToPlay
{
    /// <summary>
    /// Entry screen: collects the Steam Web API key (stored only in
    /// PlayerPrefs, spec V1) and a SteamID — auto-filled from Steamworks when
    /// available, manual otherwise (spec V10) — then loads the library.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        public TMP_InputField apiKeyInput;
        public TMP_InputField steamIdInput;
        public Button loadButton;
        public TMP_Text statusText;
        public LibraryFetcher fetcher;

        const string ApiKeyPref = "dtp.webApiKey";
        const string SteamIdPref = "dtp.steamId64";

        void Start()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (apiKeyInput != null)
                apiKeyInput.text = PlayerPrefs.GetString(ApiKeyPref, string.Empty);

            if (steamIdInput != null)
            {
                var steam = SteamManager.Instance;
                if (steam != null && steam.TryGetSteamId(out ulong id))
                    steamIdInput.text = id.ToString();
                else
                    steamIdInput.text = PlayerPrefs.GetString(SteamIdPref, string.Empty);
            }

            if (loadButton != null)
                loadButton.onClick.AddListener(OnLoadClicked);
            SetStatus(string.Empty);
        }

        public void OnLoadClicked()
        {
            string key = apiKeyInput != null ? apiKeyInput.text.Trim() : string.Empty;
            if (key.Length == 0)
            {
                SetStatus("Enter your Steam Web API key.");
                return;
            }

            ulong steamId = ResolveSteamId();
            if (steamId == 0)
            {
                SetStatus("Enter a valid SteamID64 (Steam not detected).");
                return;
            }

            PlayerPrefs.SetString(ApiKeyPref, key);
            PlayerPrefs.SetString(SteamIdPref, steamId.ToString());
            PlayerPrefs.Save();

            if (loadButton != null)
                loadButton.interactable = false;
            SetStatus("Loading library…");
            StartCoroutine(fetcher.Fetch(key, steamId, OnLoaded, OnError));
        }

        ulong ResolveSteamId()
        {
            // A filled-in field wins so any profile can be browsed; Steamworks
            // is the fallback for the signed-in user.
            string manual = steamIdInput != null ? steamIdInput.text.Trim() : string.Empty;
            if (ulong.TryParse(manual, out ulong parsed) && parsed != 0)
                return parsed;

            var steam = SteamManager.Instance;
            if (steam != null && steam.TryGetSteamId(out ulong fromSteam))
                return fromSteam;
            return 0;
        }

        void OnLoaded(List<GameInfo> games)
        {
            GameLibrary.SetGames(games);
            SceneManager.LoadScene(SceneNames.Corridor);
        }

        void OnError(string message)
        {
            SetStatus(message);
            if (loadButton != null)
                loadButton.interactable = true;
        }

        void SetStatus(string message)
        {
            if (statusText != null)
                statusText.text = message;
        }
    }
}
