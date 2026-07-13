using DoorwayToPlay.Core;
using NUnit.Framework;

namespace DoorwayToPlay.Tests
{
    public class LayoutTests
    {
        const float Spacing = 5f;
        const float HalfWidth = 1.95f;

        // V8: doors alternate left/right.
        [Test]
        public void Doors_AlternateSides()
        {
            Assert.Less(CorridorLayout.GetDoorPose(0, Spacing, HalfWidth).Position.x, 0f);
            Assert.Greater(CorridorLayout.GetDoorPose(1, Spacing, HalfWidth).Position.x, 0f);
            Assert.Less(CorridorLayout.GetDoorPose(2, Spacing, HalfWidth).Position.x, 0f);
        }

        // V8: consecutive doors on the same side sit exactly one spacing apart.
        [Test]
        public void SameSideDoors_SpacedBySpacing()
        {
            float z0 = CorridorLayout.GetDoorPose(0, Spacing, HalfWidth).Position.z;
            float z2 = CorridorLayout.GetDoorPose(2, Spacing, HalfWidth).Position.z;
            Assert.AreEqual(Spacing, z2 - z0, 0.0001f);
        }

        [Test]
        public void PairedDoors_ShareSameZ()
        {
            float z0 = CorridorLayout.GetDoorPose(0, Spacing, HalfWidth).Position.z;
            float z1 = CorridorLayout.GetDoorPose(1, Spacing, HalfWidth).Position.z;
            Assert.AreEqual(z0, z1, 0.0001f);
        }

        [Test]
        public void Doors_FaceCorridorCenter()
        {
            Assert.AreEqual(90f, CorridorLayout.GetDoorPose(0, Spacing, HalfWidth).YawDegrees);
            Assert.AreEqual(-90f, CorridorLayout.GetDoorPose(1, Spacing, HalfWidth).YawDegrees);
        }

        [Test]
        public void TotalLength_CoversAllRows()
        {
            // 10 doors = 5 rows of pairs.
            Assert.AreEqual(CorridorLayout.StartOffset * 2f + 5f * Spacing,
                CorridorLayout.TotalLength(10, Spacing), 0.0001f);
            // Odd count still needs a full extra row.
            Assert.AreEqual(CorridorLayout.TotalLength(10, Spacing),
                CorridorLayout.TotalLength(9, Spacing), 0.0001f);
        }

        [Test]
        public void SegmentCount_CoversTotalLength()
        {
            int count = CorridorLayout.SegmentCount(100, Spacing, 5f);
            Assert.GreaterOrEqual(count * 5f, CorridorLayout.TotalLength(100, Spacing));
        }
    }
}
