using DoorwayToPlay.Core;
using UnityEngine;

namespace DoorwayToPlay
{
    /// <summary>
    /// Raycasts from the camera; when a door is in range shows the prompt and
    /// launches on E (spec V9).
    /// </summary>
    public class InteractionController : MonoBehaviour
    {
        public SteamConfig config;
        public Camera playerCamera;

        float Range => config != null ? config.interactRange : 2f;

        void Update()
        {
            if (playerCamera == null)
                return;

            Transform cam = playerCamera.transform;
            if (Physics.Raycast(new Ray(cam.position, cam.forward), out RaycastHit hit, Range))
            {
                var door = hit.collider.GetComponentInParent<DoorController>();
                if (door != null && door.Game != null)
                {
                    HUDController.Prompt($"Press E to enter {door.GameName}");
                    HUDController.Info(door.Game);
                    if (Input.GetKeyDown(KeyCode.E))
                        door.LaunchGame();
                    return;
                }
            }
            HUDController.ClearPrompt();
        }
    }
}
