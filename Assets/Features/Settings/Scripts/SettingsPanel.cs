using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 설정 패널 UI. 값은 SettingsService에서 읽고, 변경은 SettingsService에 전달한다.
/// 프리팹으로 만들어 타이틀/게임 중 어디서든 재사용.
/// </summary>
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] Slider volumeSlider;
    [SerializeField] Button closeButton;

    void Awake()
    {
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.onValueChanged.AddListener(SettingsService.SetMasterVolume);
        closeButton.onClick.AddListener(Close);
    }

    void OnEnable()
    {
        // 열릴 때 현재 값 표시. 이벤트는 발생시키지 X
        volumeSlider.SetValueWithoutNotify(SettingsService.MasterVolume);
    }

    void OnDisable()
    {
        SettingsService.Save();
    }

    public void Open() => gameObject.SetActive(true);
    public void Close() => gameObject.SetActive(false);
}