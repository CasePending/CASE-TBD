using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 엔딩 카드 한 장. 받은 데이터를 그리기만 한다.
/// 이미지는 비율을 유지한 채 프레임을 가득 채우고, 넘치는 부분은 마스크가 자른다.
/// </summary>
public class EndingSlot : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] AspectRatioFitter imageFitter;
    [SerializeField] TMP_Text titleText;

    [Tooltip("미해금 때 보여줄 공통 이미지")]
    [SerializeField] Sprite lockedSprite;

    public void Setup(EndingData data, bool isUnlocked)
    {
        titleText.text = isUnlocked ? data.title : "???";
        ApplySprite(isUnlocked ? data.image : lockedSprite);
    }

    void ApplySprite(Sprite sprite)
    {
        image.enabled = sprite != null;
        if (sprite == null) return;

        image.sprite = sprite;

        // 가로 / 세로 비율. Fitter가 이 값으로 프레임을 덮을 크기를 계산한다
        imageFitter.aspectRatio = sprite.rect.width / sprite.rect.height;
    }
}