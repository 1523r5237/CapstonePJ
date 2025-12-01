using UnityEngine;
using UnityEngine.UI;

public class HPBar : MonoBehaviour
{
    public Slider slider;

    // 시작할 때 한 번 초기화(선택 사항)
    public void Init(int current, int max)
    {
        if (slider == null) return;

        slider.minValue = 0f;
        slider.maxValue = 1f;              // 0~1 비율로 사용
        UpdateHP(current, max);
    }

    // 체력 변경 시마다 이 함수만 호출해서 갱신
    public void UpdateHP(int current, int max)
    {
        if (slider == null || max <= 0) return;

        slider.value = (float)current / max;
    }
}
