using UnityEngine;

namespace DoorwayToPlay.Core
{
    public struct DoorPose
    {
        public Vector3 Position;
        public float YawDegrees;
    }

    /// <summary>
    /// Pure corridor layout math. Doors alternate left/right along +Z, one
    /// pair per spacing step (spec V8). Door local +Z faces the corridor
    /// center so the player always sees the front.
    /// </summary>
    public static class CorridorLayout
    {
        /// <summary>Distance from the player spawn to the first door pair.</summary>
        public const float StartOffset = 5f;

        public static DoorPose GetDoorPose(int index, float spacing, float corridorHalfWidth)
        {
            bool left = index % 2 == 0;
            float x = left ? -corridorHalfWidth : corridorHalfWidth;
            float z = StartOffset + (index / 2) * spacing;
            float yaw = left ? 90f : -90f;
            return new DoorPose
            {
                Position = new Vector3(x, 0f, z),
                YawDegrees = yaw
            };
        }

        public static float TotalLength(int doorCount, float spacing)
        {
            int rows = (doorCount + 1) / 2;
            return StartOffset * 2f + rows * spacing;
        }

        public static int SegmentCount(int doorCount, float spacing, float segmentLength)
        {
            return Mathf.CeilToInt(TotalLength(doorCount, spacing) / segmentLength);
        }
    }
}
