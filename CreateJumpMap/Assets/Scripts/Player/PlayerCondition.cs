// using System;
using System.Collections;
using UnityEngine;

/*
public interface IDamageable
{
    void TakePhysicalDamage(int Damage);
}
 */

public class PlayerCondition : MonoBehaviour    // , IDamageable
{
    private Coroutine healCoroutine;

    public UICondition userConditions;

    Condition health { get { return userConditions.health; } }

    /*
    public delegate void OnTakeDamage();
    public event OnTakeDamage onTakeDamage;
    // = public event Action onTakeDamage;
     */

    void Update()
    {
        health.Subtract(health.passiveValue * Time.deltaTime);

        if (health.curValue == 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        health.Add(amount);
    }

    public void HealOnTime(float value, float duration)
    {
        if (healCoroutine != null)              // 이미 회복 Coroutine이 실행중인 경우
        {
            StopCoroutine(healCoroutine);       // 실행중인 회복 Coroutine 비활성화
        }

        healCoroutine = StartCoroutine(HealCoroutine(value, duration));
    }

    private IEnumerator HealCoroutine(float value, float duration)      // Coroutine 함수 생성 (아이템의 효과 값, 아이템의 효과 지속 시간 참조)
    {
        float cooldown = 1f;            // 소비 아이템 효과의 시간 간격 정의
        float remaining = duration;     // 소비 아이템의 남은 시간 정의

        while (remaining > 0f)
        {
            Heal(value);
            remaining -= cooldown;
            yield return new WaitForSeconds(cooldown);      // Coroutine 대기_cooldown 만큼
        }

        healCoroutine = null;
    }

    public void Die()
    {
        Debug.Log("으앙 쥬금ㅠ");
    }

    /*
    public void TakePhysicalDamage(int Damage)
    {
        health.Subtract(Damage);
        onTakeDamage?.Invoke();
    }
     */
}
