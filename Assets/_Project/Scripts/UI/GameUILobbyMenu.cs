using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CloudHop
{
    public sealed partial class GameUI
    {
        private GameObject midClouds;

        private void UpdateLobbyHero()
        {
            // The idle sprites have a foot pivot. Anchor it to the grass, independent of tail and hair padding.
            var sprite = assets.characters[selectedCharacter].sprite;
            lobbyHero.sprite = sprite;
            var size = sprite.rect.size;
            lobbyHero.rectTransform.sizeDelta = size * Mathf.Min(240f / size.x, 330f / size.y);
            lobbyHero.rectTransform.pivot = sprite.pivot / size;
        }

        private void BuildLobbyMenu()
        {
            midClouds = GameObject.Find("Layered Background/05 Mid Clouds");
            var options = Rect(lobby.transform, "Lobby Options", new Vector2(260,-175), new Vector2(400,240));
            string[] names = { "Stages", "Ranking", "Settings", "Quit" };
            Vector2[] positions = { new Vector2(0,78), new Vector2(0,0), new Vector2(-102,-78), new Vector2(102,-78) };
            for (int i = 0; i < names.Length; i++)
            {
                var button = lobby.transform.Find(names[i]).GetComponent<Button>();
                var rect = (RectTransform)button.transform;
                rect.SetParent(options, false);
                rect.anchoredPosition = positions[i];
                rect.sizeDelta = i < 2 ? new Vector2(360,74) : new Vector2(194,64);
                button.GetComponent<Image>().sprite = HudArt.Get("LobbyPlainButton");
                var label = button.GetComponentInChildren<TMP_Text>();
                label.fontSize = label.fontSizeMax = i < 2 ? 28 : 23;
                label.fontSizeMin = i < 2 ? 24 : 20;
            }
        }
    }
}
