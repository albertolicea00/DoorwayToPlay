using DoorwayToPlay.Core;
using TMPro;
using UnityEngine;

namespace DoorwayToPlay
{
    /// <summary>
    /// Corridor HUD: interaction prompt, hovered-game info panel, and timed
    /// center-screen messages ("Launching…", errors). Static accessors are
    /// null-safe so gameplay code never depends on the HUD existing.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        public static HUDController Instance { get; private set; }

        public TMP_Text promptText;
        public GameObject infoPanel;
        public TMP_Text infoNameText;
        public TMP_Text infoHoursText;
        public TMP_Text messageText;

        float messageUntil;

        void Awake()
        {
            Instance = this;
            SetPrompt(string.Empty);
            if (messageText != null)
                messageText.text = string.Empty;
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        void Update()
        {
            if (messageText != null && messageText.text.Length > 0 && Time.unscaledTime > messageUntil)
                messageText.text = string.Empty;
        }

        public static void Prompt(string text)
        {
            if (Instance != null)
                Instance.SetPrompt(text);
        }

        public static void ClearPrompt()
        {
            if (Instance != null)
                Instance.SetPrompt(string.Empty);
        }

        public static void Info(GameInfo game)
        {
            if (Instance == null || game == null)
                return;
            if (Instance.infoPanel != null)
                Instance.infoPanel.SetActive(true);
            if (Instance.infoNameText != null)
                Instance.infoNameText.text = game.name;
            if (Instance.infoHoursText != null)
                Instance.infoHoursText.text = game.playtimeMinutes > 0
                    ? $"{game.PlaytimeHours:0.#} h played"
                    : "Never played";
        }

        public static void Message(string text, float duration = 3f)
        {
            if (Instance == null || Instance.messageText == null)
                return;
            Instance.messageText.text = text;
            Instance.messageUntil = Time.unscaledTime + duration;
        }

        void SetPrompt(string text)
        {
            if (promptText != null)
                promptText.text = text;
            if (text.Length == 0 && infoPanel != null)
                infoPanel.SetActive(false);
        }
    }
}
