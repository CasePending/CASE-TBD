using UnityEngine;

/// <summary>
/// 엔딩 해금 상태 보관/저장. UI를 알지 못한다.
/// 엔딩은 정수 id(0부터)로 구분한다.
/// </summary>
public static class EndingService
{
    const string KeyPrefix = "EndingUnlocked_";
    public static event System.Action OnChanged;

    public static bool IsUnlocked(int endingId) =>
        PlayerPrefs.GetInt(KeyPrefix + endingId, 0) == 1;

    /// <summary>엔딩을 본 시점에 호출. 즉시 저장한다.</summary>
    public static void Unlock(int endingId)
    {
        PlayerPrefs.SetInt(KeyPrefix + endingId, 1);
        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }

    public static void ResetAll(int endingCount)
    {
        for (int i = 0; i < endingCount; i++)
            PlayerPrefs.DeleteKey(KeyPrefix + i);
        PlayerPrefs.Save();
        OnChanged?.Invoke();
    }
}