using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public struct Tutorial
{
    public string title;
    public string description;
}

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorials")]
    [SerializeField] private Tutorial[] tutorials = new Tutorial[6];
    [SerializeField] private Sprite[] tutorialImages = new Sprite[6];
    [SerializeField] private int currPage = 1;
    [SerializeField] private int maxPage = 6;

    [Header("Inspector")]
    [SerializeField] private GameObject tutorialUI;
    [SerializeField] private Image tutorialImage;
    [SerializeField] private TextMeshProUGUI tutorialTitle;
    [SerializeField] private TextMeshProUGUI tutorialDesc;
    [SerializeField] private TextMeshProUGUI tutorialPage;
    [SerializeField] private Button prevButton;
    [SerializeField] private TextMeshProUGUI nextButtonText;
    [SerializeField] private TMP_SpriteAsset anyEnergyIcon;
   
    private void Start()
    {
        SetTutorialTitle();
        SetTutorialDesc();
        UpdateTutorial(1);
    }

    public void UpdateTutorial(int page)
    {
        tutorialImage.sprite = tutorialImages[page - 1];
        tutorialTitle.text = tutorials[page - 1].title;
        tutorialDesc.text = tutorials[page - 1].description;
        tutorialPage.text = $"{page} / {maxPage}";

        Color color = prevButton.image.color;

        if (page == 1)
            color.a = 0.5f;
        else
            color.a = 1f;

        prevButton.image.color = color;

        if (page == 6)
            nextButtonText.text = "닫기";
    }

    public void NextPage()
    {
        if (currPage >= maxPage)
        {
            Destroy(tutorialUI);
        }
        else
        {
            currPage++;
            currPage = Mathf.Clamp(currPage, 1, maxPage);
            UpdateTutorial(currPage);
        }
    }

    public void PrevPage()
    {
        currPage--;
        currPage = Mathf.Clamp(currPage, 1, maxPage);
        UpdateTutorial(currPage);
    }

    private void SetTutorialTitle()
    {
        tutorials[0].title = "1. 공격하는 법";
        tutorials[1].title = "2. 방어하는 법";
        tutorials[2].title = "3. 에너지 소모";
        tutorials[3].title = "4. 에너지 창";
        tutorials[4].title = "5. 턴 종료";
        tutorials[5].title = "6. 세트";
    }

    private void SetTutorialDesc()
    {
        tutorialDesc.spriteAsset = anyEnergyIcon;
        tutorialDesc.richText = true;

        tutorials[0].description
            = "공격 카드를 사용해 적을 쓰러트리세요. 사용된 카드는 버린 카드 더미로 옮겨집니다.\n\n" +
            "공격 카드는 파워와 대미지 두 가지 수치를 가집니다.\n\n" +
            "파워는 공격을 막을 때 비교하는 수치, 대미지는 상대에게 입히는 피해량을 나타내는 수치입니다.";

        tutorials[1].description
            = "적이 공격을 한다면 방어 카드를 원하는 만큼 사용해 막으세요.\n\n" +
            "방어 카드는 별도의 실드 수치를 가지며 실드의 총합이 파워 이상의 값을 가져야 공격을 막을 수 있습니다.\n\n" +
            "방어 카드 이외의 모든 카드는 1만큼의 고정 실드 수치를 가집니다.\n\n" +
            "만약 공격을 막지 못했다면 공격카드의 대미지 수치만큼 체력에 피해를 받습니다";

        tutorials[2].description
            = "카드에 마우스를 갖다 대서 상세 정보를 볼 수 있습니다.\n\n" +
            "카드를 사용할 때는 에너지가 소모되며 카드가 소모하는 에너지의 양은 카드의 우측 상단에 아이콘으로 표시됩니다.\n\n" +
            "에너지에는 색이 존재합니다. 또한 <sprite name=\"UI_AnyEnergy_Tutorial\">과 같은 숫자 코스트가 존재하는데, 이는 무작위 에너지를 1개 지불해야 한다는 뜻입니다";

        tutorials[3].description
            = "에너지 창에는 현재 에너지가 얼마나 남았는지가 표시됩니다.\n\n" +
            "에너지를 클릭해 사용 상태로 전환할 수 있으며, 이 상태의 에너지는 다른 에너지보다 먼저 소모됩니다.\n\n" +
            "에너지는 내 턴 시작시 2만큼 회복되며 최대 5까지 가질 수 있습니다.\n\n" +
            "내 턴에 패의 카드를 우클릭해서 해당 카드 색의 에너지를 1 획득하는 행동인 차지를 원하는 만큼 할 수 있습니다.";

        tutorials[4].description
            = "모든 행동을 마쳤다면 턴을 종료하세요.\n\n" +
            "턴이 종료되면 패의 카드를 세트할 수 있습니다.\n\n" +
            "세트가 종료되면 패가 5장이 될 때까지 새로 카드를 뽑게 됩니다.\n\n" +
            "뽑을 카드 더미가 비었다면 버린 카드 더미를 섞어 뽑을 카드 더미로 보충합니다.";

        tutorials[5].description
            = "상대 턴에 방어를 할 때는 오직 세트된 카드만을 사용할 수 있습니다.\n\n" +
            "세트는 최대 4장까지 할 수 있습니다.";
    }
}
