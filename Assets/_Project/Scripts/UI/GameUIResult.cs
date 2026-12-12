using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace CloudHop
{
    public sealed partial class GameUI
    {
        private TMP_Text resultBest, resultRun, resultMedal;
        private Button retryButton;
        private readonly TMP_Text[] resultItemCounts = new TMP_Text[3];
        private static readonly Color ResultMuted = new Color(.40f,.46f,.57f);
        private RectTransform Rounded(Transform parent,string name,Vector2 at,Vector2 size,Color color,float radius=24)
        {
            var rect=Rect(parent,name,at,size);
            var shape=rect.gameObject.AddComponent<RoundedPanel>();
            shape.color=color;shape.Radius=radius;shape.raycastTarget=false;
            return rect;
        }
        private TMP_Text ResultText(Transform parent,string name,string text,Vector2 at,Vector2 size,int fontSize,Color color)
        {
            var label=Label(parent,text,at,size,fontSize,color);
            label.name=name;label.outlineWidth=0;
            label.fontMaterial.DisableKeyword("UNDERLAY_ON");
            label.fontMaterial.DisableKeyword("OUTLINE_ON");
            return label;
        }
        private Button ResultButton(string name,string text,Vector2 at,Vector2 size,bool primary,System.Action action)
        {
            var button=Button(result.transform,name,text,at,size,primary ? "UI_Large_Cyan" : "UI_Large_White",action);
            var label=button.GetComponentInChildren<TMP_Text>();
            label.color=Ink;
            label.fontSize=label.fontSizeMax=23;label.fontSizeMin=19;label.outlineWidth=0;
            label.fontMaterial.DisableKeyword("UNDERLAY_ON");
            return button;
        }
        private void BuildResultUI()
        {
            Rounded(result.transform,"Result Shadow",new Vector2(0,-7),new Vector2(680,700),new Color(.02f,.05f,.12f,.22f),32);
            Rounded(result.transform,"Result Card",Vector2.zero,new Vector2(680,700),new Color(.98f,.99f,1f),32);
            Picture(result.transform,"UI_Banner_Cream_Blank",new Vector2(0,285),new Vector2(650,100));
            resultTitle=ResultText(result.transform,"Result Title",UIText.Get("result.over"),new Vector2(0,285),new Vector2(590,48),32,Ink);
            ResultText(result.transform,"Score Caption",UIText.Get("result.current_score"),new Vector2(0,226),new Vector2(500,28),18,ResultMuted);
            resultScore=ResultText(result.transform,"Current Score","0",new Vector2(0,165),new Vector2(590,90),68,Ink);
            resultBest=ResultText(result.transform,"Best Score","",new Vector2(0,106),new Vector2(590,30),19,ResultMuted);
            resultRun=ResultText(result.transform,"Run Summary","",new Vector2(0,60),new Vector2(590,62),16,ResultMuted);
            resultRun.richText=false;
            resultMedal=ResultText(result.transform,"Collection Medal","",new Vector2(0,-199),new Vector2(590,28),16,ResultMuted);
            continueButton=ResultButton("Next",UIText.Get("common.next_stage"),new Vector2(-146,-255),new Vector2(274,60),true,ContinueFromResult);
            retryButton=ResultButton("Retry",UIText.Get("common.retry"),new Vector2(146,-255),new Vector2(274,60),false,RetryOrNewRun);

            var home=ResultText(result.transform,"Result Home",UIText.Get("result.home"),new Vector2(0,-314),new Vector2(204,48),20,new Color(.24f,.35f,.52f));
            home.raycastTarget=true;
            home.fontStyle |= FontStyles.Underline;
            var link=home.gameObject.AddComponent<Button>();
            link.targetGraphic=home;
            var colors=link.colors;
            colors.highlightedColor=colors.selectedColor=new Color(.42f,.92f,1f);
            colors.pressedColor=new Color(.28f,.64f,.85f);
            link.colors=colors;
            link.onClick.AddListener(()=>{ CloudAudio.Cue("beltHandle1",.32f); ShowLobby(); });
        }

        private void ArrangeResultActions(bool clear)
        {
            bool paired = clear && (!stages.IsLastStage || run.Completed);
            continueButton.gameObject.SetActive(paired);
            continueButton.GetComponentInChildren<TMP_Text>(true).text=UIText.Get(run.Completed ? "common.rankings" : "common.next_stage");
            retryButton.GetComponentInChildren<TMP_Text>().text=UIText.Get(run.Completed ? "result.new_run" : "common.retry");
            ((RectTransform)retryButton.transform).anchoredPosition=new Vector2(paired ? 146 : 0,-255);
            retryButton.image.sprite=assets.Find(paired ? "UI_Large_White" : "UI_Large_Cyan");
            FocusButton(result,paired ? "Next" : "Retry");
        }
        private void BuildResultCollection()
        {
            var table=Rect(result.transform,"Collected Items Table",Vector2.zero,new Vector2(580,180));
            resultCoinPanel=table.gameObject;
            ResultText(table,"Item Heading",UIText.Get("result.item"),new Vector2(-175,-2),new Vector2(180,26),16,ResultMuted);
            ResultText(table,"Count Heading",UIText.Get("result.amount"),new Vector2(213,-2),new Vector2(80,26),16,ResultMuted);
            Sprite[] icons={CloudCoinArt.Silver,CloudCoinArt.Sprite,CloudCoinArt.Crystal};
            string[] keys={"result.silver","result.gold","result.crystal"};
            for(int i=0;i<3;i++)
            {
                var row=Rounded(table,"Collection Row "+i,new Vector2(0,-48-i*50),new Vector2(580,44),new Color(.93f,.95f,.98f),12);
                var icon=Picture(row,null,new Vector2(-245,0),new Vector2(34,34));
                icon.name="Item Icon";icon.sprite=icons[i];
                var name=ResultText(row,"Item Name",UIText.Get(keys[i]),new Vector2(-75,0),new Vector2(250,30),20,Ink);
                name.alignment=TextAlignmentOptions.Left;
                resultItemCounts[i]=ResultText(row,"Item Count","0",new Vector2(213,0),new Vector2(90,32),24,Ink);
            }
        }
    }
}
