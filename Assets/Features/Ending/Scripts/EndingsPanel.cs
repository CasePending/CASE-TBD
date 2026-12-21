using UnityEngine;
using UnityEngine.UI;

public class EndingsPanel : MonoBehaviour
{
    [SerializeField] EndingData[] endings;
    [SerializeField] EndingSlot[] slots;
    [SerializeField] Button closeButton;

    void Awake()
    {
        closeButton.onClick.AddListener(Close);
    }

    void OnEnable()
    {
        EndingService.OnChanged += Refresh;
        Refresh();
    }

    void OnDisable()
     {
         EndingService.OnChanged -= Refresh;
     }

void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            bool hasData = i < endings.Length && endings[i] != null;
            slots[i].gameObject.SetActive(hasData);
            if (!hasData) continue;

            slots[i].Setup(endings[i], EndingService.IsUnlocked(i));
        }
    }

    public void Open() => gameObject.SetActive(true);
    public void Close() => gameObject.SetActive(false);
}