using System.Collections;
using System.Collections.Generic;
using DoorwayToPlay.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DoorwayToPlay
{
    /// <summary>
    /// Builds the corridor from GameLibrary: repeatable segments plus one door
    /// per game. Instantiation is spread across frames and distant objects are
    /// deactivated so 2000-game libraries stay smooth (spec V7).
    /// </summary>
    public class CorridorManager : MonoBehaviour
    {
        public SteamConfig config;
        public GameObject doorPrefab;
        public GameObject segmentPrefab;
        public Transform player;
        public float segmentLength = 5f;

        const int CullBatchSize = 256;

        readonly List<GameObject> doors = new List<GameObject>();
        readonly List<GameObject> segments = new List<GameObject>();
        List<GameInfo> games;
        int cullCursor;

        float Spacing => config != null ? config.doorSpacing : 5f;
        float CullDistance => config != null ? config.cullDistance : 60f;
        int PerFrame => config != null ? Mathf.Max(1, config.doorsPerFrame) : 20;
        float HalfWidth => (config != null ? config.corridorWidth : 4f) * 0.5f - 0.05f;

        void Start()
        {
            games = new List<GameInfo>(GameLibrary.Games);
            if (games.Count == 0)
            {
                // Scene opened without a loaded library — nothing to show.
                SceneManager.LoadScene(SceneNames.MainMenu);
                return;
            }
            StartCoroutine(SpawnRoutine());
        }

        IEnumerator SpawnRoutine()
        {
            int segmentCount = CorridorLayout.SegmentCount(games.Count, Spacing, segmentLength) + 2;
            for (int i = 0; i < segmentCount; i++)
            {
                Vector3 pos = new Vector3(0f, 0f, -segmentLength + (i + 0.5f) * segmentLength);
                segments.Add(Instantiate(segmentPrefab, pos, Quaternion.identity, transform));
                if ((i + 1) % PerFrame == 0)
                    yield return null;
            }

            for (int i = 0; i < games.Count; i++)
            {
                DoorPose pose = CorridorLayout.GetDoorPose(i, Spacing, HalfWidth);
                GameObject door = Instantiate(doorPrefab, pose.Position,
                    Quaternion.Euler(0f, pose.YawDegrees, 0f), transform);
                var controller = door.GetComponent<DoorController>();
                if (controller != null)
                    controller.Init(games[i]);
                doors.Add(door);
                if ((i + 1) % PerFrame == 0)
                    yield return null;
            }
        }

        void Update()
        {
            if (player == null)
                return;
            CullSlice(doors);
            CullSlice(segments);
        }

        // Walks a rolling window each frame instead of every object every frame.
        void CullSlice(List<GameObject> list)
        {
            if (list.Count == 0)
                return;
            float playerZ = player.position.z;
            int start = cullCursor % list.Count;
            for (int i = 0; i < Mathf.Min(CullBatchSize, list.Count); i++)
            {
                int index = (start + i) % list.Count;
                GameObject go = list[index];
                if (go == null)
                    continue;
                bool visible = Mathf.Abs(go.transform.position.z - playerZ) <= CullDistance;
                if (go.activeSelf != visible)
                    go.SetActive(visible);
            }
            cullCursor += CullBatchSize;
        }
    }
}
