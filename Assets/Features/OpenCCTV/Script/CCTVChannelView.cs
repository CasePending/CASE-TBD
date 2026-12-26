using UnityEngine;
using UnityEngine.UI;

public class CCTVChannelView : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("채널 설정")]
    [SerializeField] private int channelIndex;
    [SerializeField] private Button selectChannelButton; // 이 화면 자체를 클릭해 확대하는 버튼

    [Header("단서 오브젝트 (메인 화면일 때만 활성화됨)")]
    [SerializeField] private GameObject[] clueObjects;

    private CCTVManager manager;
    private int defaultSiblingIndex;

    public void Init(CCTVManager cctvManager, int index)
    {
        manager = cctvManager;
        channelIndex = index;

        if (selectChannelButton != null)
        {
            selectChannelButton.onClick.RemoveAllListeners();
            selectChannelButton.onClick.AddListener(() => manager.FocusChannel(channelIndex));
        }

        // 초기 상태는 단서 비활성화
        SetCluesInteractable(false);
    }

    // 메인 확대 상태 여부에 따라 화면 선택 버튼과 내부 단서 활성화 전환
    public void SetFocusedMode(bool isFocused)
    {
        if (isFocused)
        {
            // 활성화된 채널을 같은 부모 내 가장 앞(맨 아래 형제)으로 올림
            transform.SetAsLastSibling();
        }
        else
        {
            // 원래 형제 순서로 복원
            transform.SetSiblingIndex(defaultSiblingIndex);
        }

        // 이미 확대된 상태라면 배경 화면 자체의 확대 클릭 버튼은 끔 (내부 단서 클릭 방해 방지)
        if (selectChannelButton != null)
        {
            selectChannelButton.interactable = !isFocused;
        }

        SetCluesInteractable(isFocused);
    }

    private void SetCluesInteractable(bool active)
    {
        if (clueObjects == null) return;

        foreach (var clue in clueObjects)
        {
            if (clue != null)
            {
                clue.SetActive(active);
            }
        }
    }
}
