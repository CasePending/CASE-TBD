using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CCTVClueItem : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("단서 정보")]
    [SerializeField] private string clueId;
    [SerializeField] private string clueTitle;
    [TextArea][SerializeField] private string clueDescription;

    [Header("획득 후 처리")]
    [SerializeField] private bool hideAfterCollected = false;

    private bool isCollected = false;
    private Button clueButton;

    private void Awake()
    {
        clueButton = GetComponent<Button>();
        clueButton.onClick.AddListener(OnClickClue);
    }

    private void OnClickClue()
    {
        if (isCollected)
        {
            Debug.Log($"[단서] 이미 획득한 단서입니다: {clueTitle}");
            return;
        }

        isCollected = true;
        Debug.Log($"[단서 획득!] ID: {clueId} / 제목: {clueTitle}\n내용: {clueDescription}");

        // TODO: 추후 인벤토리/단서 수첩 매니저나 WorldFlags에 기록하는 코드 연결
        // ClueNotebook.Instance.AddClue(clueId, clueTitle, clueDescription);

        if (hideAfterCollected)
        {
            gameObject.SetActive(false);
        }
    }
}
