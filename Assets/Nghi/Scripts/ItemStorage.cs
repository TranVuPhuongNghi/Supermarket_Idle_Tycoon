using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;
public class ItemStorage : MonoBehaviour
{
    [Header("Storage Settings")]
    private ItemData itemData; // Dữ liệu của item trong kho
    [SerializeField] private int maxItemAmount = 30; // Số lượng item tối đa trong kho
    [SerializeField] private int currentItemAmount = 0; // Số lượng item hiện tại trong kho

    public event Action<int, int> OnStorageItemAmountChanged; // Sự kiện số lượng item thay đổi (current, max)

    public ItemData ItemData => itemData; // Property để truy cập dữ liệu item
    public int CurrentItemAmount => currentItemAmount; // Property để truy cập số lượng item hiện tại
    public int MaxItems => maxItemAmount; // Property để truy cập số lượng item tối đa
    public bool IsFull => currentItemAmount >= maxItemAmount; // Kiểm tra kho có đầy không
    public bool IsEmpty => currentItemAmount <= 0; // Kiểm tra kho có rỗng không
    public bool NeedsReFill => currentItemAmount <= maxItemAmount * 0.5f; // Kiểm tra kho có cần fill không

    public void SetItemData(ItemData data)
    {
        itemData = data;
    }

    public void SetMaxAmount(int max)
    {
        maxItemAmount = max;
    }

    public void Add(int amount)
    {
        int oldAmount = currentItemAmount;

        currentItemAmount = Mathf.Clamp(currentItemAmount + amount, 0, maxItemAmount);

        if (oldAmount != currentItemAmount)
        {
            OnStorageItemAmountChanged?.Invoke(currentItemAmount, maxItemAmount);
        }
    }

    public bool Remove(int amount)
    {
        if (currentItemAmount < amount) return false;

        currentItemAmount -= amount;

        OnStorageItemAmountChanged?.Invoke(currentItemAmount, maxItemAmount);
        return true;
    }
}

