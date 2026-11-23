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
        public IEnumerator PrimaryActionAndExpandableOptionsWork()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/CloudHop.unity");
            yield return new EnterPlayMode();
            yield return null; yield return null;
            var ui = Object.FindFirstObjectByType<GameUI>();
            var start = GameObject.Find("Start").GetComponent<Button>();
            var menu = GameObject.Find("Lobby Menu").GetComponent<Button>();
            var options = GameObject.Find("Lobby Options").GetComponent<CanvasGroup>();
            var practice = GameObject.Find("Stages").GetComponent<Button>();
            Assert.IsTrue(ui.IsLobby);
            Assert.AreEqual(start.gameObject, EventSystem.current.currentSelectedGameObject);
            Assert.AreEqual(0, options.alpha);
            Assert.IsFalse(options.blocksRaycasts);
            Assert.IsFalse(practice.IsInteractable());
            Assert.Greater(((RectTransform)start.transform).rect.height, ((RectTransform)menu.transform).rect.height * 1.5f);
            StringAssert.StartsWith("UI_Medium_Cream", start.GetComponent<Image>().sprite.name);
            Assert.AreNotEqual(start.GetComponent<Image>().sprite, menu.GetComponent<Image>().sprite);
            GameUITests.Capture("lobby-primary-1920",1920,1080);
            GameUITests.Capture("lobby-primary-1024",1024,768);
            menu.onClick.Invoke();
            Assert.AreEqual(1, options.alpha);
            Assert.IsTrue(options.blocksRaycasts);
            Assert.IsTrue(practice.IsInteractable());
            yield return new WaitForSecondsRealtime(.2f);
            GameUITests.Capture("lobby-options-1920",1920,1080);
            GameUITests.Capture("lobby-options-1024",1024,768);
            GameObject.Find("Settings").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Settings Back").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(ui.IsLobby);
            Assert.AreEqual("Settings", EventSystem.current.currentSelectedGameObject.name);
            menu.onClick.Invoke();
            Assert.IsFalse(practice.IsInteractable());
            menu.onClick.Invoke();
            practice.onClick.Invoke();
            GameObject.Find("Back").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(0, options.alpha, "Returning home resets the menu");
            menu.onClick.Invoke();
            GameObject.Find("Ranking").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Ranking Home").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual(0, options.alpha);
            start.onClick.Invoke();
            Assert.IsFalse(ui.IsLobby);
            Assert.IsNotNull(GameObject.Find("Nickname"));
            GameObject.Find("Name Back").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(ui.IsLobby);
            Assert.AreEqual(0, options.alpha);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        }
    }
}
