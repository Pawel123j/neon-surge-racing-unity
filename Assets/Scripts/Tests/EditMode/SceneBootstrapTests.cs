using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace NeonSurge.Tests
{
    /// <summary>
    /// Every controlling object (race manager, car, camera, audio listener) is created by GameBootstrap.Awake each
    /// time the scene loads. The saved scene must therefore hold exactly one bootstrap and none of those objects;
    /// otherwise each scene entry adds a second car, HUD and listener.
    /// </summary>
    public sealed class SceneBootstrapTests
    {
        private const string ScenePath = "Assets/Scenes/NeonSurge.unity";

        private static int ScriptReferences(string sceneText, string scriptPath)
        {
            var meta = File.ReadAllText(scriptPath + ".meta");
            var guid = Regex.Match(meta, "(?m)^guid: ([0-9a-f]{32})$").Groups[1].Value;
            Assert.That(guid, Is.Not.Empty, "no GUID in " + scriptPath + ".meta");
            return Regex.Matches(sceneText, "m_Script: \\{fileID: 11500000, guid: " + guid + ",").Count;
        }

        [Test]
        public void SavedSceneHoldsOneBootstrapAndNoPrebuiltControllers()
        {
            var scene = File.ReadAllText(ScenePath);
            Assert.That(ScriptReferences(scene, "Assets/Scripts/Runtime/GameBootstrap.cs"), Is.EqualTo(1));
            Assert.That(ScriptReferences(scene, "Assets/Scripts/Runtime/RaceManager.cs"), Is.Zero);
            Assert.That(ScriptReferences(scene, "Assets/Scripts/Runtime/NeonCarController.cs"), Is.Zero);
            Assert.That(Regex.Matches(scene, "(?m)^--- !u!(20|81) ").Count, Is.Zero, "no saved Camera or AudioListener");
        }
    }
}
