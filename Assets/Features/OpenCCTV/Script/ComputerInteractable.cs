using UnityEngine;
using UnityEngine.EventSystems;

public class ComputerInteractable : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("연결할 CCTV 매니저")]
    [SerializeField] private CCTVManager cctvManager;

    private void OnMouseDown()
    {
        // 이미 UI(CCTV 캔버스 등)가 열려있을 때 뒤쪽 스프라이트가 중복 클릭되는 현상 방지
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (cctvManager != null)
        {
            cctvManager.OpenCCTVCanvas();
        }
    }
}
