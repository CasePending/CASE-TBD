#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class EndingDebugMenu
{
    const int EndingCount = 3; // 임시 슬롯 수

    [MenuItem("Tools/Endings/Unlock All")]
    static void UnlockAll()
    {
        for (int i = 0; i < EndingCount; i++) EndingService.Unlock(i);
        Debug.Log("[Endings] 전체 해금");
    }

    [MenuItem("Tools/Endings/Reset")]
    static void Reset()
    {
        EndingService.ResetAll(EndingCount);
        Debug.Log("[Endings] 초기화");
    }
}
#endif