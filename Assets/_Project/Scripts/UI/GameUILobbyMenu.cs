using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CloudHop
{
    public sealed partial class GameUI
    {
        private CanvasGroup lobbyOptions;
        private bool lobbyMenuOpen;
        private TMP_Text lobbyMenuLabel;

        private void BuildLobbyMenu()
        {
            var options = Rect(lobby.transform, "Lobby Options", new Vector2(260,-205), new Vector2(400,170));
            lobbyOptions = options.gameObject.AddComponent<CanvasGroup>();
            string[] names = { "Stages", "Settings", "Ranking", "Quit" };
            for (int i = 0; i < names.Length; i++)
            {
                var button = lobby.transform.Find(names[i]).GetComponent<Button>();
                var rect = (RectTransform)button.transform;
                rect.SetParent(options, false);
                rect.anchoredPosition = new Vector2(i % 2 == 0 ? -102 : 102, i < 2 ? 42 : -42);
                rect.sizeDelta = new Vector2(194,68);
                button.GetComponent<Image>().sprite = assets.Find("UI_Large_Cyan");
                var label = button.GetComponentInChildren<TMP_Text>();
                label.fontSize = label.fontSizeMax = 25;
                label.fontSizeMin = 22;
            }
            var menu = Button(lobby.transform, "Lobby Menu", UIText.Get("lobby.menu"),
                new Vector2(260,-82), new Vector2(270,64), "UI_Large_Cyan", () => SetLobbyMenu(!lobbyMenuOpen));
            lobbyMenuLabel = menu.GetComponentInChildren<TMP_Text>();
            lobbyMenuLabel.fontSize = lobbyMenuLabel.fontSizeMax = 25;
            SetLobbyMenu(false);
        }

        private void SetLobbyMenu(bool open)
        {
            if (lobbyOptions == null) return;
            lobbyMenuOpen = open;
            // Keep hidden options out of pointer and keyboard interaction together.
            lobbyOptions.alpha = open ? 1 : 0;
            lobbyOptions.interactable = open;
            lobbyOptions.blocksRaycasts = open;
            lobbyMenuLabel.text = UIText.Get(open ? "lobby.menu_close" : "lobby.menu");
            if (lobby.activeInHierarchy) FocusButton(lobby,"Lobby Menu");
        }
    }
}
