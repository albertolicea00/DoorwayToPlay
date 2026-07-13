using DoorwayToPlay.Core;
using NUnit.Framework;

namespace DoorwayToPlay.Tests
{
    public class ParserTests
    {
        const string ValidJson =
            "{\"response\":{\"game_count\":2,\"games\":[" +
            "{\"appid\":440,\"name\":\"Team Fortress 2\",\"playtime_forever\":120}," +
            "{\"appid\":570,\"name\":\"Dota 2\",\"playtime_forever\":0}]}}";

        // V2: every entry in the payload maps to exactly one GameInfo.
        [Test]
        public void Parse_ValidJson_ReturnsAllGames()
        {
            ParseResult result = OwnedGamesParser.Parse(ValidJson);

            Assert.AreEqual(ParseStatus.Success, result.Status);
            Assert.AreEqual(2, result.Games.Count);
            Assert.AreEqual(440, result.Games[0].appId);
            Assert.AreEqual("Team Fortress 2", result.Games[0].name);
            Assert.AreEqual(120, result.Games[0].playtimeMinutes);
            Assert.AreEqual(570, result.Games[1].appId);
        }

        // V5: private profiles return {"response":{}} — treated as no games.
        [Test]
        public void Parse_PrivateProfileShape_ReturnsEmpty()
        {
            Assert.AreEqual(ParseStatus.Empty, OwnedGamesParser.Parse("{\"response\":{}}").Status);
        }

        // V5: explicit zero games.
        [Test]
        public void Parse_ZeroGames_ReturnsEmpty()
        {
            const string json = "{\"response\":{\"game_count\":0,\"games\":[]}}";
            Assert.AreEqual(ParseStatus.Empty, OwnedGamesParser.Parse(json).Status);
        }

        // V4: malformed payloads must not throw.
        [Test]
        public void Parse_Malformed_ReturnsError()
        {
            Assert.AreEqual(ParseStatus.Error, OwnedGamesParser.Parse("not json at all").Status);
            Assert.AreEqual(ParseStatus.Error, OwnedGamesParser.Parse(null).Status);
            Assert.AreEqual(ParseStatus.Error, OwnedGamesParser.Parse("").Status);
            Assert.AreEqual(ParseStatus.Error, OwnedGamesParser.Parse("{}").Status);
        }

        [Test]
        public void Parse_MissingName_GetsFallbackName()
        {
            const string json =
                "{\"response\":{\"game_count\":1,\"games\":[{\"appid\":10,\"playtime_forever\":5}]}}";
            ParseResult result = OwnedGamesParser.Parse(json);

            Assert.AreEqual(ParseStatus.Success, result.Status);
            Assert.AreEqual("App 10", result.Games[0].name);
        }
    }
}
