using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace CloudHop.Tests
{
    public sealed class LobbyMenuTests
    {
        [UnityTest]
        public IEnumerator PrimaryActionAndAlwaysVisibleOptionsWork()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/CloudHop.unity");
            yield return new EnterPlayMode();
            yield return null; yield return null;
            var ui = Object.FindFirstObjectByType<GameUI>();
            var start = GameObject.Find("Start").GetComponent<Button>();
            Assert.IsNull(GameObject.Find("Lobby Menu"));
            var options = GameObject.Find("Lobby Options").GetComponent<RectTransform>();
            var practice = GameObject.Find("Stages").GetComponent<Button>();
            Assert.IsTrue(ui.IsLobby);
            Assert.IsTrue(options.gameObject.activeInHierarchy);
            Assert.AreEqual(start.gameObject, EventSystem.current.currentSelectedGameObject);
            Assert.IsTrue(practice.IsInteractable());
            Assert.Greater(((RectTransform)start.transform).rect.height, ((RectTransform)practice.transform).rect.height * 1.5f);
            StringAssert.StartsWith("UI_Medium_Cream", start.GetComponent<Image>().sprite.name);
            Assert.AreNotEqual(start.GetComponent<Image>().sprite, practice.GetComponent<Image>().sprite);
            GameUITests.Capture("lobby-primary-1920",1920,1080);
            GameUITests.Capture("lobby-primary-1024",1024,768);
            Assert.IsTrue(practice.IsInteractable());
            yield return new WaitForSecondsRealtime(.2f);
            GameUITests.Capture("lobby-options-1920",1920,1080);
            GameUITests.Capture("lobby-options-1024",1024,768);
            GameObject.Find("Settings").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Settings Back").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(ui.IsLobby);
            Assert.IsTrue(options.gameObject.activeInHierarchy);
            Assert.AreEqual("Settings", EventSystem.current.currentSelectedGameObject.name);
            Assert.IsTrue(practice.IsInteractable());
            practice.onClick.Invoke();
            GameObject.Find("Back").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Ranking").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Ranking Home").GetComponent<Button>().onClick.Invoke();
            start.onClick.Invoke();
            Assert.IsFalse(ui.IsLobby);
            Assert.IsNotNull(GameObject.Find("Nickname"));
            GameObject.Find("Name Back").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(ui.IsLobby);
            Assert.IsTrue(options.gameObject.activeInHierarchy);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        }
    }
}
