using System.Collections.Generic;
using DoorwayToPlay.Core;
using NUnit.Framework;

namespace DoorwayToPlay.Tests
{
    public class OwnershipTests
    {
        [SetUp]
        public void SetUp() => GameLibrary.Clear();

        [TearDown]
        public void TearDown() => GameLibrary.Clear();

        // V3: only appIds present in the fetched library count as owned.
        [Test]
        public void Owns_OnlyForFetchedAppIds()
        {
            GameLibrary.SetGames(new List<GameInfo>
            {
                new GameInfo { appId = 440, name = "Team Fortress 2" },
                new GameInfo { appId = 570, name = "Dota 2" }
            });

            Assert.IsTrue(GameLibrary.Owns(440));
            Assert.IsTrue(GameLibrary.Owns(570));
            Assert.IsFalse(GameLibrary.Owns(999999));
        }

        [Test]
        public void SetGames_ReplacesPreviousLibrary()
        {
            GameLibrary.SetGames(new List<GameInfo> { new GameInfo { appId = 1 } });
            GameLibrary.SetGames(new List<GameInfo> { new GameInfo { appId = 2 } });

            Assert.IsFalse(GameLibrary.Owns(1));
            Assert.IsTrue(GameLibrary.Owns(2));
            Assert.AreEqual(1, GameLibrary.Games.Count);
        }

        [Test]
        public void Clear_EmptiesLibrary()
        {
            GameLibrary.SetGames(new List<GameInfo> { new GameInfo { appId = 1 } });
            GameLibrary.Clear();

            Assert.AreEqual(0, GameLibrary.Games.Count);
            Assert.IsFalse(GameLibrary.Owns(1));
        }
    }
}
