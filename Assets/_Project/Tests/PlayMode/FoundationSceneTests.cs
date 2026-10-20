using System.Collections;
using System.Linq;
using NUnit.Framework;
using Outpost.Core;
using Outpost.Input;
using Outpost.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Outpost.Tests
{
    public sealed class FoundationSceneTests
    {
        [UnityTearDown]
        public IEnumerator ReturnToHome()
        {
            SceneManager.LoadScene("Home");
            yield return null;
            Time.timeScale = 1;
        }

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

        [UnityTest]
        public IEnumerator MovementAndAimRemainIndependent()
        {
            SceneManager.LoadScene("Arena01");
            yield return null;
            yield return null;
            Object.FindFirstObjectByType<FoundationSession>().enabled = false;
            var player = Object.FindFirstObjectByType<PlayerController>();
            player.Simulate(new PlayerCommand(Vector2.right, Vector3.forward * 20, false, false), 0.1f, 0);
            Assert.That(player.transform.position.x, Is.GreaterThan(0.45f));
            Assert.That(player.transform.forward.z, Is.GreaterThan(0.99f));
        }

        [UnityTest]
        public IEnumerator DodgeDistanceIsStableAtThirtySixtyAnd144FramesPerSecond()
        {
            foreach (var rate in new[] { 30, 60, 144 })
            {
                SceneManager.LoadScene("Arena01");
                yield return null;
                yield return null;
                Object.FindFirstObjectByType<FoundationSession>().enabled = false;
                var player = Object.FindFirstObjectByType<PlayerController>();
                var config = Resources.Load<PlayerConfig>("PlayerConfig");
                double elapsed = 0;
                while (elapsed < config.DodgeDuration)
                {
                    var step = (float)System.Math.Min(1.0 / rate, config.DodgeDuration - elapsed);
                    player.Simulate(new PlayerCommand(Vector2.right, Vector3.right * 20, elapsed == 0, false), step, elapsed);
                    elapsed += step;
                }
                Assert.That(player.transform.position.x, Is.EqualTo(config.DodgeDistance).Within(0.03f), "Frame rate: " + rate);
            }
        }

        [UnityTest]
        public IEnumerator DodgeStopsAtCover()
        {
            SceneManager.LoadScene("Arena01");
            yield return null;
            yield return null;
            Object.FindFirstObjectByType<FoundationSession>().enabled = false;
            var player = Object.FindFirstObjectByType<PlayerController>();
            var controller = player.GetComponent<CharacterController>();
            controller.enabled = false;
            player.transform.position = new Vector3(3, 0, -6);
            controller.enabled = true;
            Physics.SyncTransforms();
            player.Simulate(new PlayerCommand(Vector2.right, Vector3.right * 20, true, false), 0.18f, 0);
            Assert.That(player.transform.position.x, Is.InRange(3.1f, 5.2f));
        }

        [UnityTest]
        public IEnumerator RepeatedTransitionsDoNotAccumulateSceneObjects()
        {
            for (var run = 0; run < 3; run++)
            {
                SceneManager.LoadScene("Arena01");
                yield return null;
                yield return null;
                Assert.That(Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
                Assert.That(Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
                Assert.That(Object.FindObjectsByType<Outpost.UI.FoundationHud>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
                Assert.That(Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
                Assert.That(InputSystem.ListEnabledActions().Count(action => action.actionMap?.name == "Desktop"), Is.EqualTo(4));
                SceneManager.LoadScene("Home");
                yield return null;
                yield return null;
                Assert.That(Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None).Length, Is.Zero);
                Assert.That(Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
                Assert.That(InputSystem.ListEnabledActions().Count(action => action.actionMap?.name == "Desktop"), Is.Zero);
            }
            LogAssert.NoUnexpectedReceived();
        }
    }
}
