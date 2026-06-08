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
    }

    // Sử dụng mảng cố định tương ứng với số slot vật lý
    private readonly Slot[] slots;
    private int maxSlots;   // Giới hạn tối đa của kho.

    public SlotReservationSystem(int _maxSlots)
    {
        this.maxSlots = _maxSlots;
        slots = new Slot[maxSlots];

        for(int i = 0; i < maxSlots; i++)
        {
            slots[i] = new Slot();
        }
    }
    public int ReservedSlotCount => slots.Count(s => s.State == SlotState.Reserved || 
    s.State == SlotState.Occupied);
    public int AvailableSlots => slots.Count(s => s.State == SlotState.Empty);

    public bool IsFull => AvailableSlots == 0;
    public bool IsEmpty => slots.All(s => s.State == SlotState.Empty);
    // Trên kệ ngoài những Slot đã đặt chỗ thì còn Slot nào có thể ngồi nữa?

    public bool ReserveSlotOfSystem(out int index)
    {
        for(int i = 0; i < maxSlots; i++)
        {
            if (slots[i].State == SlotState.Empty)
            {
                slots[i].State = SlotState.Reserved;
                index = i;
                return true;
            }
        }
        index = -1;
        return false;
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
    }

    // Tách item theo thứ tự TỪNG MÓN từ CUỐI MẢNG về đầu
    // (stack behavior — lấy cái xếp sau cùng trước).
    public List<ItemStack> DetachSpecificType(ItemData itemData, int amount)
    {
        List<ItemStack> foundValidObj = new List<ItemStack>();
        // Duyệt ngược — lấy item xếp sau cùng trước (LIFO / stack behavior)
        for (int i = maxSlots - 1; i >= 0 && foundValidObj.Count < amount; i--)
        {
            if(slots[i].ItemStack != null && 
                slots[i].ItemStack.ItemData == itemData &&
                slots[i].State == SlotState.Occupied)
            {
                foundValidObj.Add(slots[i].ItemStack);
                slots[i].State = SlotState.Empty;
                slots[i].ItemStack = null;
            }
        }
        return foundValidObj;
    }

    public void CancelReservation(List<int> reservedIndices)
    {
        foreach(int i in reservedIndices)
        {
            if(i >= 0 && i < maxSlots && slots[i].State == SlotState.Reserved)
            {
                slots[i].State = SlotState.Empty;
            }
        }
    }

    // Trả về số lượng những ItemStack hợp lệ trong List đã Reserve i;

    public int GetCountOfValidItem(ItemData itemData) =>
        slots.Count(s => s.ItemStack != null &&
        s.ItemStack.ItemData == itemData && s.State == SlotState.Occupied);

    // Trả về danh sách HashSet các loại ItemStack đang có (không trùng lặp)
    public HashSet<ItemData> GetTypeOfItemData() =>
        new HashSet<ItemData>(slots.Where(s => s.State == SlotState.Occupied && 
        s.ItemStack != null).
            Select(s => s.ItemStack.ItemData));

}

