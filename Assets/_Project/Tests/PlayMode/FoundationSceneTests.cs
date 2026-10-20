using System.Collections;
using NUnit.Framework;
using Outpost.Core;
using Outpost.Input;
using Outpost.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Outpost.Tests
{
    public sealed class FoundationSceneTests
    {
        [UnityTest]
        public IEnumerator BootstrapArrivesAtHome()
        {
            SceneManager.LoadScene("Bootstrap");
            yield return null;
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Home"));
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator ArenaCreatesOnePlayerAndRestoresTimeOnExit()
        {
            SceneManager.LoadScene("Arena01");
            yield return null;
            yield return null;
            Assert.That(Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
            Assert.That(Camera.main, Is.Not.Null);
            var session = Object.FindFirstObjectByType<FoundationSession>();
            session.SetPaused(true);
            Assert.That(Time.timeScale, Is.Zero);
            SceneManager.LoadScene("Home");
            yield return null;
            Assert.That(Time.timeScale, Is.EqualTo(1));
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator MovementNormalizesDiagonalInputAndStopsAtArenaWall()
        {
            SceneManager.LoadScene("Arena01");
            yield return null;
            yield return null;
            var session = Object.FindFirstObjectByType<FoundationSession>();
            session.enabled = false;
            var player = Object.FindFirstObjectByType<PlayerController>();
            var command = new PlayerCommand(new Vector2(1, 1), new Vector3(20, 0, 0), false, false);
            var start = player.transform.position;
            player.Simulate(command, 0.1f, 0);
            var distance = Vector2.Distance(new Vector2(start.x, start.z), new Vector2(player.transform.position.x, player.transform.position.z));
            Assert.That(distance, Is.EqualTo(0.5f).Within(0.03f));
            var right = new PlayerCommand(Vector2.right, Vector3.right * 20, false, false);
            for (var i = 0; i < 100; i++) player.Simulate(right, 0.1f, i * 0.1);
            Assert.That(player.transform.position.x, Is.LessThan(17));
            SceneManager.LoadScene("Home");
            yield return null;
        }
    }
}
