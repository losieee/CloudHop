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
            var midClouds = GameObject.Find("Layered Background").transform.Find("05 Mid Clouds").gameObject;
            Assert.IsFalse(midClouds.activeSelf);
            var options = GameObject.Find("Lobby Options").GetComponent<RectTransform>();
            var practice = GameObject.Find("Stages").GetComponent<Button>();
            Assert.IsTrue(ui.IsLobby);
            Assert.IsTrue(options.gameObject.activeInHierarchy);
            Assert.AreEqual(start.gameObject, EventSystem.current.currentSelectedGameObject);
            Assert.IsTrue(practice.IsInteractable());
            Assert.Greater(((RectTransform)start.transform).rect.height, ((RectTransform)practice.transform).rect.height * 1.5f);
            StringAssert.StartsWith("UI_Medium_Cream", start.GetComponent<Image>().sprite.name);
            Assert.AreEqual("LobbyPlainButton", practice.image.sprite.name);
            Assert.AreEqual("LobbyPlainButton", GameObject.Find("Ranking").GetComponent<Button>().image.sprite.name);
            GameUITests.Capture("lobby-primary-1920",1920,1080);
            GameUITests.Capture("lobby-primary-1024",1024,768);
            Assert.IsTrue(practice.IsInteractable());
            yield return new WaitForSecondsRealtime(.2f);
            int previous = ui.SelectedCharacter;
            bool hadCharacter = PlayerPrefs.HasKey("CloudHop.Character");
            try
            {
                ui.SelectCharacter(2);
                var hero = GameObject.Find("Lobby Hero").GetComponent<Image>();
                Assert.AreEqual(hero.sprite.pivot / hero.sprite.rect.size, hero.rectTransform.pivot);
                Assert.AreEqual("Lobby Ground", hero.transform.parent.name);
                Assert.AreEqual(new Vector2(0,59), hero.rectTransform.anchoredPosition);
                GameUITests.Capture("lobby-options-1920",1920,1080);
                GameUITests.Capture("lobby-options-1024",1024,768);
            }
            finally
            {
                ui.SelectCharacter(previous);
                if (!hadCharacter)
                {
                    PlayerPrefs.DeleteKey("CloudHop.Character");
                    PlayerPrefs.Save();
                }
            }
            GameObject.Find("Settings").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Settings Back").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(ui.IsLobby);
            Assert.IsTrue(options.gameObject.activeInHierarchy);
            Assert.AreEqual("Settings", EventSystem.current.currentSelectedGameObject.name);
            Assert.IsTrue(practice.IsInteractable());
            practice.onClick.Invoke();
            Assert.IsTrue(midClouds.activeSelf);
            var second = GameObject.Find("Stage 2").GetComponent<Button>();
            Assert.IsTrue(second.IsInteractable());
            StringAssert.StartsWith("UI_Card_Gold", second.image.sprite.name);
            GameUITests.Capture("02-stage-select");
            GameObject.Find("Back").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Ranking").GetComponent<Button>().onClick.Invoke();
            GameObject.Find("Ranking Home").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(midClouds.activeSelf);
            start.onClick.Invoke();
            Assert.IsFalse(ui.IsLobby);
            Assert.IsNotNull(GameObject.Find("Nickname"));
            GameObject.Find("Name Back").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(ui.IsLobby);
            Assert.IsTrue(options.gameObject.activeInHierarchy);
        }

        [UnityTest]
        public IEnumerator PortraitHoverPreviewsAndClickSelects()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/CloudHop.unity");
            yield return new EnterPlayMode();
            yield return null;
            var ui = Object.FindFirstObjectByType<GameUI>();
            int previous = ui.SelectedCharacter;
            bool hadCharacter = PlayerPrefs.HasKey("CloudHop.Character");
            try
            {
                ui.ShowCharacters(0);
                var screen = GameObject.Find("Character Selection");
                Assert.IsNull(screen.transform.Find("UI_Decoration_Cloud"));
                Assert.IsNull(GameObject.Find("Layered Background/05 Mid Clouds"));
                Assert.AreEqual(5, screen.GetComponentsInChildren<Button>().Length);
                var pointer = new PointerEventData(EventSystem.current);
                var fox = GameObject.Find("Character 2");
                var glow = fox.transform.Find("Portrait Glow").GetComponent<Image>();
                ui.SelectCharacter(0);
                yield return null;
                Assert.Less(glow.canvasRenderer.GetAlpha(), .01f);
                ExecuteEvents.Execute(fox, pointer, ExecuteEvents.pointerEnterHandler);
                yield return new WaitForSecondsRealtime(.18f);
                Assert.Greater(glow.canvasRenderer.GetAlpha(), .95f);
                Assert.AreEqual(0, ui.SelectedCharacter);
                GameUITests.Capture("character-hover");
                ExecuteEvents.Execute(fox, pointer, ExecuteEvents.pointerExitHandler);
                yield return new WaitForSecondsRealtime(.18f);
                Assert.Less(glow.canvasRenderer.GetAlpha(), .01f);
                for (int i = 0; i < 3; i++)
                {
                    var target = GameObject.Find("Character " + i);
                    Canvas.ForceUpdateCanvases();
                    foreach (var child in new[] { "Portrait", "Label" })
                    {
                        pointer.position = RectTransformUtility.WorldToScreenPoint(null, target.transform.Find(child).position);
                        var hits = new System.Collections.Generic.List<RaycastResult>();
                        EventSystem.current.RaycastAll(pointer, hits);
                        Assert.IsNotEmpty(hits);
                        Assert.AreEqual(target, hits[0].gameObject);
                        ExecuteEvents.Execute(hits[0].gameObject, pointer, ExecuteEvents.pointerClickHandler);
                    }
                    Assert.AreEqual(i, ui.SelectedCharacter);
                    Assert.IsNotNull(target.transform.Find("Label/UI_Checkbox_Checked"));
                    Assert.IsTrue(target.transform.Find("Label/UI_Checkbox_Checked").gameObject.activeInHierarchy);
                    GameUITests.Capture("character-" + i);
                }
                fox.GetComponent<Button>().Select();
                var down = new AxisEventData(EventSystem.current) { moveDir = MoveDirection.Down };
                ExecuteEvents.Execute(fox, down, ExecuteEvents.moveHandler);
                Assert.AreEqual("Character Play", EventSystem.current.currentSelectedGameObject.name);
                GameObject.Find("Character Play").GetComponent<Button>().onClick.Invoke();
                yield return null;
                Assert.IsFalse(ui.IsSelectingCharacter);
                Assert.AreEqual(2, ui.SelectedCharacter);
                var player = Object.FindFirstObjectByType<PlayerController>();
                Assert.AreSame(fox.transform.Find("Portrait").GetComponent<Image>().sprite,
                    player.GetComponentInChildren<SpriteRenderer>().sprite);
            }
            finally
            {
                ui.SelectCharacter(previous);
                if (!hadCharacter)
                {
                    PlayerPrefs.DeleteKey("CloudHop.Character");
                    PlayerPrefs.Save();
                }
            }
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        }
    }
}
