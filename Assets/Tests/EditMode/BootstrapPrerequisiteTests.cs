using NUnit.Framework;
using TMPro;
using UnityEditor;

namespace DoorwayToPlay.Tests
{
    public class BootstrapPrerequisiteTests
    {
        // V11: TMP essentials must be imported before bootstrap/scene generation;
        // a fresh clone that skips the -importPackage phase fails here instead of
        // producing fontless prefabs.
        [Test]
        public void TestV11_TmpEssentialResourcesImported()
        {
            Assert.IsTrue(AssetDatabase.IsValidFolder("Assets/TextMesh Pro"),
                "TMP Essential Resources missing — run the -importPackage phase (spec V11).");
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            Assert.IsNotNull(font, "LiberationSans SDF font asset missing (spec V11).");
        }
    }
}
