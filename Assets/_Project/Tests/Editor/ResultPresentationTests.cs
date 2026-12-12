using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;
namespace CloudHop.Tests
{
    public sealed class ResultPresentationTests
    {
        [UnityTest]
        public IEnumerator ScoresCollectionIconsAndRetryAreCorrect()
        {
            SessionState.SetBool("ResultTest.HadBest",PlayerPrefs.HasKey("CloudHop.BestScore.v1"));
            SessionState.SetInt("ResultTest.Best",PlayerPrefs.GetInt("CloudHop.BestScore.v1",0));
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/CloudHop.unity");
            yield return new EnterPlayMode();yield return null;yield return null;
            Click("Stages");Click("Stage 1");Click("Character Play");yield return null;
            var ui=Object.FindFirstObjectByType<GameUI>();
            var game=Object.FindFirstObjectByType<GameManager>();
            var stages=Object.FindFirstObjectByType<StageDirector>();
            var player=Object.FindFirstObjectByType<PlayerController>();
            var score=Object.FindFirstObjectByType<ScoreManager>();
            player.GetComponent<ChargeInput>().enabled=false;
            var items=stages.CurrentCourse.GetComponent<StageCollectibles>();
            for(int i=0;i<7;i++)score.RegisterLanding(stages.CurrentCourse.Platforms[i]);
            for(int i=0;i<12;i++)items.CollectItem(1,player);
            for(int i=0;i<2;i++)items.CollectItem(5,player);
            items.CollectItem(0,player);
            player.GetComponent<Rigidbody2D>().position=new Vector2(0,-10);
            yield return WaitFor(game,GameState.GameOver);
            Assert.AreEqual(score.Score.ToString(),Text("Current Score").text);
            Assert.Greater(Text("Current Score").fontSize,Text("Best Score").fontSize*2);
            Assert.AreEqual(UIText.Get("result.best_score",score.Best),Text("Best Score").text);
            string[] expected={"12","2","1 / 3"};
            for(int i=0;i<3;i++) {
                var row=GameObject.Find("Collection Row "+i).transform;
                Assert.AreEqual(expected[i],row.Find("Item Count").GetComponent<TMP_Text>().text);
                Assert.IsNotNull(row.Find("Item Icon").GetComponent<Image>().sprite);
            }
            Assert.AreEqual("크리스탈",GameObject.Find("Collection Row 2").transform.Find("Item Name").GetComponent<TMP_Text>().text);
            Assert.IsNotNull(GameObject.Find("Result Card").GetComponent<RoundedPanel>());
            Canvas.ForceUpdateCanvases();
            var card=GameObject.Find("Result Card").GetComponent<CanvasRenderer>();
            Assert.IsNotNull(card,"Rounded card needs a CanvasRenderer");
            var mesh=card.GetMesh();
            Assert.Greater(mesh.vertexCount,4,"The card must draw its rounded geometry");
            var home=GameObject.Find("Result Home");
            Assert.AreEqual("로비로 가기",home.GetComponent<TMP_Text>().text);
            Assert.IsNull(home.GetComponent<Image>());
            Assert.IsNull(GameObject.Find("Next"));
            Assert.AreEqual(0,GameObject.Find("Retry").GetComponent<RectTransform>().anchoredPosition.x);
            GameUITests.Capture("result-modern-1920",1920,1080);
            GameUITests.Capture("result-modern-1024",1024,768);
            Click("Retry");yield return null;
            Assert.AreEqual(0,items.Crystals);Assert.AreEqual(0,items.GoldCount);Assert.AreEqual(0,items.SilverCount);
            ui.CurrentRun.Begin("구름모험가");
            player.GetComponent<Rigidbody2D>().position=new Vector2(0,-10);
            yield return WaitFor(game,GameState.GameOver);
            Assert.AreEqual(score.Score.ToString(),Text("Current Score").text,"Timed runs must not overwrite current score");
            StringAssert.Contains("구름모험가",Text("Run Summary").text);
            Assert.AreEqual("0 / 3",GameObject.Find("Collection Row 2").transform.Find("Item Count").GetComponent<TMP_Text>().text);
            GameUITests.Capture("result-modern-timed",1920,1080);
            Click("Result Home");Assert.IsTrue(ui.IsLobby);
            Click("Stages");Click("Stage 1");Click("Character Play");yield return null;
            items=stages.CurrentCourse.GetComponent<StageCollectibles>();items.CollectItem(0,player);
            var finish=stages.CurrentCourse.Platforms.Last().GetComponent<Collider2D>().bounds;
            player.ResetPlayer(new Vector3(finish.center.x,finish.max.y+.48f,0));
            yield return WaitFor(game,GameState.StageClear);
            Assert.IsNotNull(GameObject.Find("Next"));
            var nextAt=GameObject.Find("Next").GetComponent<RectTransform>().anchoredPosition;
            var retryAt=GameObject.Find("Retry").GetComponent<RectTransform>().anchoredPosition;
            Assert.AreEqual(nextAt.y,retryAt.y);
            Assert.Less(nextAt.x,retryAt.x);
            Assert.Less(GameObject.Find("Result Home").GetComponent<RectTransform>().anchoredPosition.y,nextAt.y);
            GameUITests.Capture("result-modern-clear",1920,1080);
            Click("Next");yield return null;Assert.AreEqual(1,stages.CurrentIndex);
        }
        static TMP_Text Text(string name)=>GameObject.Find(name).GetComponent<TMP_Text>();
        static void Click(string name)=>GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
        static IEnumerator WaitFor(GameManager game,GameState state)
        {
            float end=Time.realtimeSinceStartup+5;
            while(game.State!=state && Time.realtimeSinceStartup<end)yield return null;
            Assert.AreEqual(state,game.State);yield return null;yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(EditorApplication.isPlaying)yield return new ExitPlayMode();
            if(SessionState.GetBool("ResultTest.HadBest",false))PlayerPrefs.SetInt("CloudHop.BestScore.v1",SessionState.GetInt("ResultTest.Best",0));
            else PlayerPrefs.DeleteKey("CloudHop.BestScore.v1");
            PlayerPrefs.Save();
        }
    }
}
