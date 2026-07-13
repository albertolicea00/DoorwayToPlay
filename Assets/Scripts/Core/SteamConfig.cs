using UnityEngine;

namespace DoorwayToPlay.Core
{
    /// <summary>
    /// Gameplay tunables. Deliberately holds no secrets: the Steam Web API
    /// key and SteamID are entered at runtime and stored in PlayerPrefs
    /// (spec V1), so this asset is safe to commit.
    /// </summary>
    [CreateAssetMenu(fileName = "SteamConfig", menuName = "DoorwayToPlay/Steam Config")]
    public class SteamConfig : ScriptableObject
    {
        [Header("Corridor")]
        [Tooltip("Distance between consecutive door pairs, in meters.")]
        public float doorSpacing = 5f;
        public float corridorWidth = 4f;

        [Header("Interaction")]
        public float interactRange = 2f;

        [Header("Player")]
        public float moveSpeed = 4f;
        public float mouseSensitivity = 2f;

        [Header("Performance")]
        [Tooltip("Doors/segments instantiated per frame while the corridor builds.")]
        public int doorsPerFrame = 20;
        [Tooltip("Doors and segments farther than this from the player are deactivated.")]
        public float cullDistance = 60f;
    }
}
