using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace CloudHop
{
    public sealed partial class GameUI
    {
        private TMP_Text coinCount, collectionGoal, collectionNotice;
        private GameObject coinPanel, crystalPanel, resultCoinPanel;
        private GameObject CoinPanel(Transform parent, Vector2 position, out TMP_Text count)
        {
            var background = Art(parent, "InfoPanel", position, new Vector2(175, 42));
            var panel = background.rectTransform; panel.name = "Cloud Coin Counter";
            background.raycastTarget = false;
            var icon = Picture(panel, null, new Vector2(-53, 0), new Vector2(34, 34));
            icon.sprite = CloudCoinArt.Sprite;
            count = Label(panel, "", new Vector2(20, 0), new Vector2(105, 34), 20, Ink);
            return panel.gameObject;
        }
        private void BuildCoinUI()
        {
            coinPanel = CoinPanel(hud.transform, new Vector2(430, 330), out coinCount);
            coinPanel.GetComponent<Image>().enabled=false;
            coinCount.color=Color.white;coinCount.outlineWidth=.15f;
            BuildResultCollection();
            crystalPanel = CoinPanel(hud.transform, new Vector2(430,280), out collectionGoal);
            crystalPanel.name = "Sky Crystal Counter";
            crystalPanel.GetComponent<Image>().enabled = false;
            crystalPanel.transform.GetChild(0).GetComponent<Image>().sprite = CloudCoinArt.Crystal;
            collectionGoal.color = Color.white;
            collectionGoal.outlineWidth = .15f;
            collectionNotice=Label(hud.transform,"",new Vector2(0,215),new Vector2(600,40),24,Color.white);
        }
        private void UpdateCoinUI()
        {
            var collection = stages.CurrentCourse.GetComponent<StageCollectibles>();
            bool visible = collection != null && collection.Total > 0;
            coinPanel.SetActive(visible); resultCoinPanel.SetActive(visible);
            if (visible) {
                coinCount.text=collection.Collected.ToString();
                collectionGoal.text=collection.Crystals + "/3";
                collectionGoal.color=Color.white;
                collectionNotice.text=Time.time<collection.NoticeUntil?collection.Notice:"";
                resultItemCounts[0].text=collection.SilverCount.ToString();
                resultItemCounts[1].text=collection.GoldCount.ToString();
                resultItemCounts[2].text=collection.Crystals+" / 3";
                resultMedal.text=UIText.Get("collect.medal."+collection.Medal);
            }
            crystalPanel.SetActive(visible);collectionNotice.gameObject.SetActive(visible);
        }
    }
}
