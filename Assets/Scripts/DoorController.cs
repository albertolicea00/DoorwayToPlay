using System.Collections;
using DoorwayToPlay.Core;
using TMPro;
using UnityEngine;

namespace DoorwayToPlay
{
    /// <summary>
    /// One door = one Steam game. Launches through the steam:// protocol,
    /// which asks the running Steam client to start the app.
    /// </summary>
    public class DoorController : MonoBehaviour
    {
        public TMP_Text nameLabel;
        [Tooltip("Pivot the door panel rotates around when opening.")]
        public Transform hinge;
        public AudioSource audioSource;
        public float openAngle = 100f;
        public float openDuration = 0.6f;

        GameInfo game;
        bool launching;

        public GameInfo Game => game;
        public string GameName => game != null ? game.name : string.Empty;

        public void Init(GameInfo info)
        {
            game = info;
            DisplayInfo();
        }

        public void DisplayInfo()
        {
            if (nameLabel != null && game != null)
                nameLabel.text = game.name;
        }

        public void LaunchGame()
        {
            if (launching)
                return;
            // Only appIds confirmed owned by the API may launch (spec V3).
            if (game == null || !GameLibrary.Owns(game.appId))
            {
                HUDController.Message(Messages.UnableToLaunch);
                return;
            }
            StartCoroutine(OpenAndLaunch());
        }

        IEnumerator OpenAndLaunch()
        {
            launching = true;
            if (audioSource != null && audioSource.clip != null)
                audioSource.Play();
            HUDController.Message($"Launching {game.name}…");

            Quaternion closed = hinge != null ? hinge.localRotation : Quaternion.identity;
            Quaternion open = closed * Quaternion.Euler(0f, openAngle, 0f);
            float elapsed = 0f;
            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                if (hinge != null)
                    hinge.localRotation = Quaternion.Slerp(closed, open, elapsed / openDuration);
                yield return null;
            }

            try
            {
                Application.OpenURL("steam://rungameid/" + game.appId);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Launch failed for appId {game.appId}: {e.Message}");
                HUDController.Message(Messages.UnableToLaunch);
            }
            launching = false;
        }
    }
}
