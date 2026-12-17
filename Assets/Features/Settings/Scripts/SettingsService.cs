using UnityEngine;

/// <summary>
/// 게임 설정 보관/저장/적용. 어느 씬에서든 접근 가능하고 UI를 알지 못함.
/// 프로토타입: 마스터 볼륨 하나.
/// </summary>
public static class SettingsService
{
    const string VolumeKey = "MasterVolume";
    const float DefaultVolume = 1f;

    public static float MasterVolume { get; private set; } = DefaultVolume;

    /// <summary>어떤 씬에서 시작하든 저장된 설정이 먼저 적용되도록 자동 로드.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Initialize() => Load();

    public static void Load()
    {
        MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, DefaultVolume));
        Apply();
    }

    /// <summary>슬라이더를 움직일 때마다 호출. 즉시 적용.</summary>
    public static void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, MasterVolume);
        Apply();
    }

    /// <summary>디스크에 기록. 패널을 닫을 때 호출.</summary>
    public static void Save() => PlayerPrefs.Save();

    static void Apply() => AudioListener.volume = MasterVolume;
}