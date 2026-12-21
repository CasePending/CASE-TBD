using UnityEngine;
using UnityEngine.UI;

public class CCTVManager : MonoBehaviour
{
    [Header("캔버스 및 레이아웃")]
    [SerializeField] private GameObject cctvCanvasRoot;
    [SerializeField] private GridLayoutGroup gridLayout; // 다중 화면 배치용 (선택 사항)

    [Header("채널 목록")]
    [SerializeField] private CCTVChannelView[] channels;

    [Header("제어 버튼")]
    [SerializeField] private Button backToGridButton; // 메인 화면 -> 전체 화면 복귀 버튼
    [SerializeField] private Button closeCanvasButton; // CCTV 캔버스 닫기 버튼

    private void Start()
    {
        // 채널 초기화
        for (int i = 0; i < channels.Length; i++)
        {
            channels[i].Init(this, i);
        }

        if (backToGridButton != null)
            backToGridButton.onClick.AddListener(ShowAllChannels);

        if (closeCanvasButton != null)
            closeCanvasButton.onClick.AddListener(CloseCCTVCanvas);

        // 시작 시 캔버스 닫아두기
        if (cctvCanvasRoot != null)
            cctvCanvasRoot.SetActive(false);
    }

    // 1. 컴퓨터 클릭 시 호출: 캔버스 열고 전체 화면 모드로 시작
    public void OpenCCTVCanvas()
    {
        cctvCanvasRoot.SetActive(true);
        ShowAllChannels();
    }

    // 2. 전체 화면(다중 채널) 보기 모드
    public void ShowAllChannels()
    {
        if (gridLayout != null)
            gridLayout.enabled = true;

        for (int i = 0; i < channels.Length; i++)
        {
            channels[i].gameObject.SetActive(true);
            channels[i].SetFocusedMode(false); // 단서 비활성화
        }

        if (backToGridButton != null)
            backToGridButton.gameObject.SetActive(false);
    }

    // 3. 특정 채널 클릭 시: 해당 화면만 메인으로 표시
    public void FocusChannel(int targetIndex)
    {
        if (gridLayout != null)
            gridLayout.enabled = false;

        for (int i = 0; i < channels.Length; i++)
        {
            bool isTarget = (i == targetIndex);
            channels[i].gameObject.SetActive(isTarget);

            if (isTarget)
            {
                // 메인 화면 크기에 꽉 차도록 RectTransform 리셋
                RectTransform rt = channels[i].GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                // 이 화면만 단서 클릭 활성화
                channels[i].SetFocusedMode(true);
            }
            else
            {
                channels[i].SetFocusedMode(false);
            }
        }

        if (backToGridButton != null)
            backToGridButton.gameObject.SetActive(true);
    }

    // 4. CCTV 캔버스 닫기
    public void CloseCCTVCanvas()
    {
        ShowAllChannels();
        cctvCanvasRoot.SetActive(false);
    }
}
