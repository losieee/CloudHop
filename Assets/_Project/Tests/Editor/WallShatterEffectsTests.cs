using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace CloudHop.Tests
{
    public sealed class WallShatterEffectsTests
    {
        private const string BestKey = "CloudHop.BestScore.v1";

        [UnityTest]
        public IEnumerator DashBreaksStoneIntoTwoChunksAndPowder()
        {
            SessionState.SetBool("WallTest.HasBest", PlayerPrefs.HasKey(BestKey));
            SessionState.SetInt("WallTest.Best", PlayerPrefs.GetInt(BestKey));
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/CloudHop.unity");
            yield return new EnterPlayMode();
            yield return Run();
        }

        private static IEnumerator Run()
        {
            yield return null;
            yield return null;
            GameObject.Find("Stages").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Stage 2").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Character Play").GetComponent<Button>().onClick.Invoke();
            var game = Object.FindFirstObjectByType<GameManager>();
            var director = Object.FindFirstObjectByType<StageDirector>();
            var player = Object.FindFirstObjectByType<PlayerController>();
            player.GetComponent<ChargeInput>().enabled = false;
            for (int stage = 1; stage <= 2; stage++)
            {
                if (stage != director.CurrentIndex) game.SelectStage(stage);
                var course = director.CurrentCourse;
                var start = course.Platforms[8].GetComponent<Collider2D>().bounds;
                var chunks = course.transform.Find("Stone chunks").GetComponent<ParticleSystem>();
                var grit = course.transform.Find("Stone grit").GetComponent<ParticleSystem>();
                var dust = course.transform.Find("Stone powder").GetComponent<ParticleSystem>();
                player.ResetPlayer(new Vector3(start.center.x, start.max.y + .48f, 0));
                Object.FindFirstObjectByType<FollowCamera>().ResetPosition();
                float deadline = Time.realtimeSinceStartup + 4;
                while (!player.IsGrounded && Time.realtimeSinceStartup < deadline) yield return null;
                Assert.AreSame(course.Platforms[8], player.GroundPlatform);
                player.Combo.AddBoost();
                player.BeginCharge();
                player.ReleaseCharge();
                while (player.IsGrounded && Time.realtimeSinceStartup < deadline) yield return null;
                Assert.IsTrue(player.TryUseBoost());
                while (chunks.particleCount == 0 && Time.realtimeSinceStartup < deadline) yield return null;
                var pieces = new ParticleSystem.Particle[3];
                Assert.AreEqual(2, chunks.GetParticles(pieces));
                float big = Mathf.Max(pieces[0].startSize, pieces[1].startSize);
                float small = Mathf.Min(pieces[0].startSize, pieces[1].startSize);
                Assert.Greater(big, small * 1.5f);
                Assert.Less(pieces[0].velocity.x * pieces[1].velocity.x, 0);
                Assert.Greater(grit.particleCount, 0);
                Assert.Greater(dust.particleCount, 0);
                float captureTime = Time.time + .22f;
                while (Time.time < captureTime && Time.realtimeSinceStartup < deadline) yield return null;
                Assert.AreEqual(2, chunks.GetParticles(pieces));
                Assert.Greater(Mathf.Abs(pieces[0].position.x - pieces[1].position.x), 1f);
                GameUITests.Capture("wall-shatter-stage-" + (stage + 1), 1920, 1080);
                while (!player.IsGrounded && Time.realtimeSinceStartup < deadline) yield return null;
                Assert.AreSame(course.Platforms[9], player.GroundPlatform, "Rebound lands on the next platform");
                game.Retry();
                Assert.AreEqual(0, chunks.particleCount + grit.particleCount + dust.particleCount);
            }
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
            Time.timeScale = 1;
            if (SessionState.GetBool("WallTest.HasBest", false)) PlayerPrefs.SetInt(BestKey, SessionState.GetInt("WallTest.Best", 0));
            else PlayerPrefs.DeleteKey(BestKey);
            PlayerPrefs.Save();
        }
    }
}
