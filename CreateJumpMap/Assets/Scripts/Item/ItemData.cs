using System;
using Unity.VisualScripting;
using UnityEngine;

public enum ItemType    // 아이템 유형_이넘 값으로 정의
{
    Consumable,
}

public enum ConsumableType  // 소비 효과 유형_이넘 값으로 정의
{
    Health,
}

[Serializable]
public class ItemDataConsumable
{
    public ConsumableType type;     // 소비 효과 유형
    public float value;             // 소비 효과 값
    public float duration;          // 소비 효과의 지속 시간
}

[CreateAssetMenu(fileName = "Item", menuName = "New Item")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    public string displayName;      // 아이템 명
    public string description;      // 아이템 설명
    public ItemType type;           // 아이템 유형
    public Sprite icon;             // 아이템 이미지
    /*
    public GameObject dropPrefab;   // 아이템 프리팹
     */

    [Header("Stacking")]
    public bool canStack;           // 아이템 중복 소지 가능 여부
    public int maxStackAmount;      // 아이템 중복 소지 최댓값

    [Header("Consumable")]          // 소비 효과 유형
    public ItemDataConsumable[] consumables;
}
