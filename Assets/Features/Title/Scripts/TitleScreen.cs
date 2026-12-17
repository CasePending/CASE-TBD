using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 타이틀 화면 컨트롤러. 메뉴 버튼 클릭을 각 동작에 연결함.
/// 프로토타입: 이어하기/새 게임/종료만 동작, 나머지는 준비 중 로그.
/// </summary>
public class TitleScreen : MonoBehaviour
{
    [Header("Menu Buttons")]
    [SerializeField] Button continueButton;
    [SerializeField] Button newGameButton;
    [SerializeField] Button loadButton;
    [SerializeField] Button endingButton;
    [SerializeField] Button creditsButton;
    [SerializeField] Button settingsButton;
    [SerializeField] Button quitButton;

    [Header("Endings")]
    [SerializeField] EndingsPanel endingsPanel;

    [Header("Credits")]
    [SerializeField] GameObject creditsPanel;
    [SerializeField] Button creditsCloseButton;

    [Header("Settings")]
    [SerializeField] SettingsPanel settingsPanel;

    void Start()
    {
        Bind(continueButton, OnContinue);
        Bind(newGameButton, OnNewGame);
        Bind(quitButton, OnQuit);
        Bind(settingsButton, () => settingsPanel.Open());

        // 크레딧
        Bind(creditsButton, () => SetCreditsVisible(true));
        Bind(creditsCloseButton, () => SetCreditsVisible(false));
        SetCreditsVisible(false);

        // 본 엔딩
        Bind(endingButton, () => endingsPanel.Open());

        // 미구현
        Bind(loadButton, () => NotReady("Load Game"));
    }

    static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

    void OnContinue()
    {
        GameFlow.ReturnToSelect(); // 챕터 선택 씬으로 이동
    }

    void OnNewGame()
    {
        ProgressService.ResetProgress();
        GameFlow.ReturnToSelect();
    }

    void OnQuit()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    void SetCreditsVisible(bool isVisible)
    {
        if (creditsPanel != null) creditsPanel.SetActive(isVisible);
    }

    static void NotReady(string menuName)
    {
        Debug.Log($"[Title] {menuName}: 준비 중");
    }
}