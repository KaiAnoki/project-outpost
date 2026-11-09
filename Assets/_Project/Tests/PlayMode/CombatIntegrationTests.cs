using System.Collections;
using NUnit.Framework;
using Outpost.Core;
using Outpost.Combat;
using Outpost.Enemies;
using Outpost.Input;
using Outpost.Persistence;
using Outpost.Waves;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Outpost.Tests
{
    public sealed class CombatIntegrationTests
    {
        private IEnumerator Load()
        {
            ProfileStore.ResetForTests();
            SceneManager.LoadScene("Arena01");
            yield return null;
            yield return null;
            Object.FindFirstObjectByType<GameSession>().SetPaused(false);
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            SceneManager.LoadScene("Home");
            yield return null;
            Time.timeScale = 1;
        }
        [UnityTest] public IEnumerator SessionHasRealCombatAndTwoIndependentWeapons()
        {
            yield return Load();
            var session = Object.FindFirstObjectByType<GameSession>();
            Assert.That(session.Health.Current, Is.EqualTo(100));
            Assert.That(session.Weapons.CurrentDefinition.Id, Is.EqualTo("pulse-rifle"));
            Assert.That(session.Weapons.CurrentCycle.Ammo, Is.EqualTo(30));
            session.Weapons.SwitchWeapon();
            Assert.That(session.Weapons.CurrentDefinition.Id, Is.EqualTo("scatter-cannon"));
            Assert.That(session.Weapons.CurrentCycle.Ammo, Is.EqualTo(6));
        }
        [UnityTest] public IEnumerator SweptProjectileDamagesEnemyOnceAndReturnsToPool()
        {
            yield return Load();
            var session = Object.FindFirstObjectByType<GameSession>();
            session.enabled = false;
            var enemy = session.Enemies.Spawn(EnemyKind.Skitter, new Vector3(0,0,4), 10001);
            enemy.enabled = false;
            session.Projectiles.Fire(new Vector3(0,1,1),Vector3.forward,60,13,true);
            session.Projectiles.Simulate(0.1f);
            Assert.That(enemy.Health.Current, Is.EqualTo(22));
            session.Projectiles.Simulate(0.1f);
            Assert.That(enemy.Health.Current, Is.EqualTo(22));
            Assert.That(session.Projectiles.ActiveCount, Is.Zero);
        }
        [UnityTest] public IEnumerator CoverStopsProjectileBeforeEnemy()
        {
            yield return Load();
            var session = Object.FindFirstObjectByType<GameSession>();
            session.enabled = false;
            var enemy = session.Enemies.Spawn(EnemyKind.Skitter,new Vector3(10,0,-6),10002);
            enemy.enabled = false;
            session.Projectiles.Fire(new Vector3(3,1,-6),Vector3.right,60,13,true);
            session.Projectiles.Simulate(0.2f);
            Assert.That(enemy.Health.Current,Is.EqualTo(35));
            Assert.That(session.Projectiles.ActiveCount,Is.Zero);
        }
        [UnityTest] public IEnumerator ProjectileStartingInsideTargetOrCoverCannotTunnel()
        {
            yield return Load();
            var session=Object.FindFirstObjectByType<GameSession>();session.enabled=false;
            var enemy=session.Enemies.Spawn(EnemyKind.Skitter,new Vector3(0,0,0.9f),30001);
            session.Projectiles.Fire(new Vector3(0,1,0.8f),Vector3.forward,60,13,true);
            session.Projectiles.Simulate(0.1f);
            Assert.That(enemy.Health.Current,Is.EqualTo(22),"Muzzle overlaps a point-blank enemy");
            var behind=session.Enemies.Spawn(EnemyKind.Skitter,new Vector3(10,0,-6),30002);
            session.Projectiles.Fire(new Vector3(7,1,-6),Vector3.right,60,13,true);
            session.Projectiles.Simulate(0.1f);
            Assert.That(behind.Health.Current,Is.EqualTo(35),"Muzzle starts inside cover");
            Assert.That(session.Projectiles.ActiveCount,Is.Zero);
        }
        [UnityTest] public IEnumerator DeadEnemyCannotAttackAndDefeatIsTerminal()
        {
            yield return Load();
            var session = Object.FindFirstObjectByType<GameSession>();
            var enemy = session.Enemies.Spawn(EnemyKind.Skitter,new Vector3(0,0,1.2f),10003);
            enemy.TakeDamage(999);
            var before = session.Health.Current;
            for(var i=0;i<30;i++) { enemy.Simulate(0.1f,i*0.1); }
            Assert.That(session.Health.Current,Is.EqualTo(before));
            session.DamagePlayer(1000);
            session.DamagePlayer(1000);
            Assert.That(session.Progress.State,Is.EqualTo(RunState.Defeat));
            Assert.That(session.Progress.DefeatEvents,Is.EqualTo(1));
        }
        [UnityTest] public IEnumerator NavigationFindsRouteAroundCover()
        {
            yield return Load();
            var session=Object.FindFirstObjectByType<GameSession>();
            session.enabled=false;
            var route=session.Navigation.FindPath(new Vector3(3,0,-6),new Vector3(11,0,-6));
            Assert.That(route.Count,Is.GreaterThan(2));
            Assert.That(route.Exists(point=>Mathf.Abs(point.z+6)>1.5f),Is.True);
        }
        [UnityTest] public IEnumerator NavigationReachesPilotHuggingCover()
        {
            yield return Load();
            var session=Object.FindFirstObjectByType<GameSession>();session.enabled=false;
            var route=session.Navigation.FindPath(new Vector3(10,0,-6),new Vector3(5,0,-6));
            Assert.That(route.Count,Is.GreaterThan(0));
            Assert.That(Vector3.Distance(route[route.Count-1],new Vector3(5,0,-6)),Is.LessThan(2));
        }
        [UnityTest] public IEnumerator PauseFreezesProjectileAndReplayCleansPools()
        {
            yield return Load();
            var session=Object.FindFirstObjectByType<GameSession>();
            session.Projectiles.Fire(new Vector3(0,1,2),Vector3.forward,20,6,true);
            session.SetPaused(true);
            var position=session.Projectiles.FirstActivePosition;
            yield return new WaitForSecondsRealtime(0.15f);
            Assert.That(session.Projectiles.FirstActivePosition,Is.EqualTo(position));
            SceneManager.LoadScene("Home"); yield return null; yield return null;
            Assert.That(Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length,Is.Zero);
            yield return Load();
            Assert.That(Object.FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length,Is.EqualTo(1));
            Assert.That(Object.FindFirstObjectByType<GameSession>().Projectiles.ActiveCount,Is.Zero);
        }
        [UnityTest] public IEnumerator BrowserFocusCallbackPausesArena()
        {
            yield return Load();
            var session=Object.FindFirstObjectByType<GameSession>();
            var entry=session.GetComponent<SceneEntry>();
            entry.PauseFromBrowser();
            Assert.That(session.IsPaused,Is.True);
            var pausedTime=Time.timeAsDouble;
            yield return new WaitForSecondsRealtime(0.15f);
            Assert.That(Time.timeAsDouble,Is.EqualTo(pausedTime).Within(0.01));
        }
        [UnityTest] public IEnumerator EnemyWindupIsReadableAndAttackEntersRecovery()
        {
            yield return Load();
            var session=Object.FindFirstObjectByType<GameSession>();session.enabled=false;
            var enemy=session.Enemies.Spawn(EnemyKind.Skitter,new Vector3(0,0,1.2f),20001);
            var now=Time.timeAsDouble+1;
            enemy.Simulate(0.01f,now);
            Assert.That(enemy.State,Is.EqualTo(EnemyState.AttackWindup));
            Assert.That(session.Health.Current,Is.EqualTo(100));
            enemy.Simulate(0.01f,now+1);
            Assert.That(enemy.State,Is.EqualTo(EnemyState.Recover));
            Assert.That(session.Health.Current,Is.EqualTo(93));
        }
        [UnityTest] public IEnumerator RuntimeSpawnWarningsProduceUniqueValidEnemies()
        {
            yield return Load();
            var session=Object.FindFirstObjectByType<GameSession>();session.enabled=false;
            var now=Time.timeAsDouble+4;
            for(var i=0;i<30;i++)session.Waves.Simulate(now+i);
            Assert.That(session.Enemies.ActiveCount,Is.EqualTo(8));
            Assert.That(session.Progress.TotalSpawned,Is.EqualTo(8));
            var ids=new System.Collections.Generic.HashSet<int>();
            foreach(var enemy in session.Enemies.All)
            {
                if(!enemy.Active)continue;
                Assert.That(ids.Add(enemy.Identity),Is.True);
                Assert.That(Vector3.Distance(enemy.transform.position,session.Player.transform.position),Is.GreaterThanOrEqualTo(8));
                Assert.That(session.Navigation.IsWalkable(enemy.transform.position),Is.True);
            }
        }
        [UnityTest] public IEnumerator DodgeInvulnerabilityExpiresAndOverdriveDoesNotProtect()
        {
            yield return Load();
            var session=Object.FindFirstObjectByType<GameSession>();session.enabled=false;
            session.Player.Simulate(new PlayerCommand(Vector2.right,Vector3.forward*20,true,false),0.01f,Time.timeAsDouble);
            Assert.That(session.DamagePlayer(7),Is.False);
            yield return new WaitForSeconds(0.2f);
            for(var i=0;i<15;i++)session.Overdrive.AddKill(false);
            Assert.That(session.Overdrive.TryActivate(Time.timeAsDouble),Is.True);
            Assert.That(session.DamagePlayer(7),Is.True);
            Assert.That(session.Health.Current,Is.EqualTo(93));
        }
        [UnityTest] public IEnumerator BossTelegraphsArcAndPulseAndEnragesBelowFortyPercent()
        {
            yield return Load();
            var session=Object.FindFirstObjectByType<GameSession>();session.enabled=false;
            var boss=session.Enemies.Spawn(EnemyKind.CoreWarden,new Vector3(0,0,6),20002);
            var brain=boss.GetComponent<BossController>();var now=Time.timeAsDouble+2;
            brain.Simulate(0.01f,now);
            Assert.That(boss.State,Is.EqualTo(EnemyState.AttackWindup));
            brain.Simulate(0.01f,now+2);
            Assert.That(brain.Arcs,Is.EqualTo(1));
            brain.Simulate(0.01f,now+5);brain.Simulate(0.01f,now+7);
            Assert.That(brain.Pulses,Is.EqualTo(1));
            boss.TakeDamage(721);
            Assert.That(brain.Aggressive,Is.True);
            boss.TakeDamage(9999);
            var hp=session.Health.Current;brain.Cancel();boss.Simulate(1,now+20);
            Assert.That(session.Health.Current,Is.EqualTo(hp));
        }
    }
}
