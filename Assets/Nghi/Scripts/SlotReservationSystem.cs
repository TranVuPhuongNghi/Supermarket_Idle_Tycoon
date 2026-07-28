using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SlotReservationSystem
{
    public enum SlotState { Empty, Reserved, Occupied }

    private class Slot // Ban đầu khởi tạo Slot Empty, rỗng 
    {
        public SlotState State = SlotState.Empty;
        public ItemStack ItemStack = null;
        public ItemData ReservedItemData = null; // Lưu loại itemData ngay khi đặt chỗ

        public void Clear()
        {
            State = SlotState.Empty;
            ItemStack = null;
            ReservedItemData = null;
        }

        public void CopyFrom(Slot other)
        {
            State = other.State;
            ItemStack = other.ItemStack;
            ReservedItemData = other.ReservedItemData;
        }
    }

    // Sử dụng mảng cố định tương ứng với số slot vật lý
    private readonly Slot[] slots;
    private int maxSlots;   // Giới hạn tối đa của kho.

    public SlotReservationSystem(int _maxSlots)
    {
        this.maxSlots = _maxSlots;
        slots = new Slot[maxSlots];

        for (int i = 0; i < maxSlots; i++)
        {
            slots[i] = new Slot();
        }
    }

    public int AvailableSlots => slots.Count(s => s.State == SlotState.Empty);
    public bool IsFull => AvailableSlots == 0;
    public bool IsEmpty => slots.All(s => s.State == SlotState.Empty);

    public ItemStack GetItemStackAt(int index)
    {
        if (index < 0 || index >= maxSlots) { return null; }

        return slots[index].ItemStack;
    }
    public bool ReserveSlotOfSystem(ItemData itemData, out int index)
    {
        return ReserveSlotInRange(0, maxSlots, itemData, out index);
    }

    public bool ReserveSlotInRange(int startIndex, int endIndex, out int index)
    {
        return ReserveSlotInRange(startIndex, endIndex, null, out index);
    }

    private bool ReserveSlotInRange(int startIndex, int endIndex, ItemData itemData, out int index)
    {
        for (int i = startIndex; i < endIndex && i < maxSlots; i++)
        {
            if (slots[i].State == SlotState.Empty)
            {
                slots[i].State = SlotState.Reserved;
                slots[i].ReservedItemData = itemData;
                index = i;
                return true;
            }
        }
        index = -1;
        return false;
    }

    // Kiểm tra range [fromIndex, toIndex) còn slot nào trống không.
    public bool HasAvailableSlotInRange(int startIndex, int endIndex)
    {
        for (int i = startIndex; i < endIndex && i < maxSlots; i++)
        {
            if (slots[i].State == SlotState.Empty) return true;
        }
        return false;
    }

    public int CountAvailableSlotInRange(int startIndex, int endIndex)
    {
        int count = 0;
        for (int i = startIndex; i < endIndex && i < maxSlots; i++)
        {
            if (slots[i].State == SlotState.Empty)
            {
                count++;
            }
        }
        return count;
    }

    public void CommitOfSystem(int index, ItemStack item)
    {
        if (index < 0 || index >= maxSlots)
        {
            Debug.LogError($"[SlotReservation] Index không hợp lệ: {index}");
            return;
        }

        slots[index].State = SlotState.Occupied;
        slots[index].ItemStack = item;
        slots[index].ReservedItemData = item.ItemData;
    }

    public List<ItemStack> DetachSpecificType(ItemData itemData, int amount)
    {
        return DetachSpecificItemInRange(itemData, amount, 0, maxSlots);
    }

    public List<ItemStack> DetachSpecificItemInRange(ItemData itemData, int amount, int startIndex,
        int endIndex)
    {
        List<ItemStack> result = new List<ItemStack>();
        int lastLowestTouchIndex = -1;

        for (int i = endIndex - 1; i >= startIndex && result.Count < amount; i--)
        {
            if (slots[i].ItemStack != null &&
                slots[i].State == SlotState.Occupied &&
                slots[i].ItemStack.ItemData == itemData
                )
            {
                result.Add(slots[i].ItemStack);
                slots[i].Clear();
                lastLowestTouchIndex = i;
            }
        }

        if (lastLowestTouchIndex != -1)
        {
            CompactRange(lastLowestTouchIndex, endIndex);
        }
        return result;
    }

    private void CompactRange(int fromIndex, int toIndex)
    {
        int clampedEnd = Mathf.Min(toIndex, maxSlots);
        if (fromIndex >= clampedEnd) return;

        List<ItemStack> occupiedItems = new List<ItemStack>();
        for (int i = fromIndex; i < clampedEnd; i++)
        {
            if (slots[i].State == SlotState.Occupied)
            {
                occupiedItems.Add(slots[i].ItemStack);
            }
        }

        for (int i = fromIndex; i < clampedEnd; i++)
        {
            if (slots[i].State != SlotState.Reserved)
            {
                slots[i].Clear();
            }
        }

        int writeIndex = fromIndex;
        foreach (ItemStack item in occupiedItems)
        {
            while (writeIndex < clampedEnd && slots[writeIndex].State == SlotState.Reserved)
            {
                writeIndex++;
            }

            if (writeIndex >= clampedEnd) break; // An toàn — về lý thuyết không bao giờ xảy ra.

            slots[writeIndex].State = SlotState.Occupied;
            slots[writeIndex].ItemStack = item;
            slots[writeIndex].ReservedItemData = item.ItemData;
            writeIndex++;
        }
    }

    public void CancelReservation(List<int> reservedIndices)
    {
        foreach (int i in reservedIndices)
        {
            if (i >= 0 && i < maxSlots && slots[i].State == SlotState.Reserved)
            {
                slots[i].Clear();
            }
        }
    }

    public float CalculateDynamicHeightOffset(int slotIndex, int maxItemPerLayer)
    {
        float heightOffset = 0f; // Nếu bên dưới trống rỗng, không có gì cả, thì trả về 0
        int currentSlotBelowIndex = slotIndex - maxItemPerLayer;

        while (currentSlotBelowIndex >= 0) // Nếu vẫn còn ô hợp lệ, chưa tới slot cuối cùng (trên cùng) 
        {
            Slot belowSlot = slots[currentSlotBelowIndex]; // Lấy thông tin của ô nằm bên dưới ra 
            // Nếu Slot bên dưới đang đặt ItemStack hoặc đang bay tới
            if (belowSlot.State != SlotState.Empty) // Nếu không trống, có hàng thì phải tính chiều cao
            {
                if (belowSlot.ItemStack != null)
                {
                    heightOffset += belowSlot.ItemStack.GetItemHeight; // Cộng dồn chiều cao của Item
                }
                // Ô bên dưới chưa có hàng thật bay vào, nhưng lại có dữ liệu (đang bay đến, đã giữ chỗ)
                else if (belowSlot.ReservedItemData != null)
                {
                    heightOffset += belowSlot.ReservedItemData.GetCalculatedHeight();
                }
            }
            currentSlotBelowIndex -= maxItemPerLayer;
        } // Thoát vòng lặp 
        return heightOffset;
    }

    // QUERY
    // Trả về danh sách HashSet các loại ItemStack đang có (không trùng lặp)
    public HashSet<ItemData> GetTypeOfItemData() =>
        new HashSet<ItemData>(slots
            .Where(s => s.ItemStack != null && s.State == SlotState.Occupied)
            .Select(s => s.ItemStack.ItemData));

    public int GetTotalItemCountOf(ItemData itemData)
    {
        return slots.Count(s =>
            (s.State == SlotState.Occupied && s.ItemStack != null && s.ItemStack.ItemData == itemData) ||
            (s.State == SlotState.Reserved && s.ReservedItemData == itemData)
        );
    }

    public IEnumerable<ItemData> GetOccupiedItemDataTopToBottom(int startIndex, int endIndex)
    {
        for (int i = Mathf.Min(endIndex, maxSlots) - 1; i >= startIndex; i--)
        {
            if (slots[i].State == SlotState.Occupied && slots[i].ItemStack != null)
            {
                yield return slots[i].ItemStack.ItemData;
            }
        }
    }
}

