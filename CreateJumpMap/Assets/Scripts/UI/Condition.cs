using UnityEngine;
using UnityEngine.UI;

public class Condition : MonoBehaviour
{
    public float curValue;      // 현재 값
    public float startValue;    // 시작 값
    public float maxValue;      // 최대 값
    public float passiveValue;  // 자동 변화 값 (if 체력 => 체력 값 자동 상숭, if 포만감 => 포만감 값 자동 감소)
    public Image uiBar;         // 변화를 적용할 Object

    void Start()
    {
        curValue = startValue;
    }

    void Update()
    {
        uiBar.fillAmount = GetPercentage();
    }

    float GetPercentage()
    {
        return curValue / maxValue;
    }

    public void Add(float value)
    {
        curValue = Mathf.Min(curValue + value, maxValue);
    }

    public void Subtract(float value)
    {
        curValue = Mathf.Max(curValue - value, 0);
    }
}
