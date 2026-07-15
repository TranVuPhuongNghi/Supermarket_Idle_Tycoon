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

        for(int i = 0; i < maxSlots; i++)
        {
            slots[i] = new Slot();
        }
    }
    //public int ReservedSlotCount => slots.Count(s => s.State == SlotState.Reserved || 
    //s.State == SlotState.Occupied);
    public int AvailableSlots => slots.Count(s => s.State == SlotState.Empty);
    public bool IsFull => AvailableSlots == 0;
    public bool IsEmpty => slots.All(s => s.State == SlotState.Empty);
    // Trên kệ ngoài những Slot đã đặt chỗ thì còn Slot nào có thể chứa hàng nữa?
    // Tìm slot Empty đầu tiên trong toàn bộ mảng và đặt chỗ.
    // Đăng ký kèm ItemData để tính toán chiều cao ItemStack

    public ItemStack GetItemStackAt(int index)
    {
        if(index < 0 || index >= maxSlots) { return null; }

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

    // Trả về Index đã đặt chỗ thành công hoặc nếu đặt chỗ không thành công thì trả về index = -1
    // Tìm slot Empty trong đoạn [fromIndex, toIndex) và đặt chỗ.
    // Multi-layer shelf gọi hàm này với range của từng layer riêng biệt.
    private bool ReserveSlotInRange(int startIndex, int endIndex, ItemData itemData, out int index)
    {
        for(int i=startIndex; i < endIndex && i < maxSlots; i++)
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
        for(int i = startIndex; i < endIndex && i < maxSlots; i++)
        {
            if (slots[i].State == SlotState.Empty) return true;
        }return false;
    }

    public int CountAvailableSlotInRange(int startIndex, int endIndex)
    {
        int count = 0;
        for(int i=startIndex;i<endIndex && i < maxSlots; i++)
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

    // Tách item theo loại, theo thứ tự duyệt ngược TỪNG MÓN từ CUỐI MẢNG về đầu
    // (stack behavior — lấy cái xếp sau cùng trước) - Last In First Out 
    public List<ItemStack> DetachSpecificType(ItemData itemData, int amount)
    {
        return DetachSpecificItemInRange(itemData, amount, 0, maxSlots);
    }

    public List<ItemStack> DetachSpecificItemInRange(ItemData itemData, int amount, int startIndex,
        int endIndex)
    {
        List<ItemStack> result = new List<ItemStack>();
        int lastLowestTouchIndex = -1;
        // Chỉ ĐÁNH DẤU rỗng ở đây, KHÔNG dồn slot ngay giữa vòng lặp
        // (tránh xáo trộn các slot chưa được duyệt tới).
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
        // Dồn 1 lần duy nhất sau khi đã tách xong toàn bộ, xóa mọi khoảng trống ở giữa.
        if (lastLowestTouchIndex != -1)
        {
            CompactRange(lastLowestTouchIndex, endIndex);
        }
        return result;
    }

    // Dồn mọi slot đang Occupied/Reserved trong [fromIndex, toIndex) xuống sát đáy fromIndex,
    // giữ nguyên thứ tự tương đối, không để hở khoảng trống ở giữa.
    // fromIndex: Vị trí bắt đầu của cái tầng cần dồn đồ (Ví dụ: Tầng Táo bắt đầu từ slot số 0).
    // toIndex: Vị trí kết thúc của cái tầng đó (Ví dụ: Tầng Táo kết thúc ở slot số 5).
    // Hàm này chỉ dồn đồ TRONG PHẠM VI cái tầng này thôi, không làm ảnh hưởng tới tầng khác.
    private void CompactRange(int fromIndex, int toIndex)
    {
        // Index xếp hàng, ở slot đầu tiên, chờ dò thấy hàng xong gọi món hàng đó về chỗ của write
        int writeIndex = fromIndex;
        // Index dò hàng, dò từ đầu tới cuối để kiểm tra xem Slot nào có hàng 
        // qua từng slot trong 1 tầng
        for (int readIndex = fromIndex; readIndex < toIndex && readIndex < maxSlots; readIndex++)
        {
            if (slots[readIndex].State == SlotState.Empty) continue; // Slot rỗng thì qua duyệt slot khác
            // Nếu Read và Write đang đứng trùng một chỗ
            // (tức là các slot đầu tiên đều đã có đồ sẵn, chưa có lỗ trống nào xuất hiện),
            // thì KHÔNG CẦN DI CHUYỂN.

            // Nếu Slot đã được đặt chỗ rồi thì không đụng vào, tiếp tục dồn vào ngay sau nó  
            if(slots[readIndex].State == SlotState.Reserved)
            {
                writeIndex = readIndex + 1;
                continue;
            }

            // Chỉ khi nào Read đã chạy xa lên phía trước (do trước đó đã bỏ qua mấy slot trống),
            // còn Write thì bị tụt lại phía sau ở một slot trống, lúc này cả 2 khác vị trí,
            // mới tiến hành dồn đồ

            // Chỉ còn lại trường hợp Occupied — an toàn để di chuyển.
            if (writeIndex != readIndex) 
            {
                //Lấy món đồ ở chỗ Read, copy/ gắn vào vị trí trống mà Write đang đứng.
                slots[writeIndex].CopyFrom(slots[readIndex]); // Hàng Slot Read bay về slot Write 
                // Sau khi chuyển đồ đi, slot cũ của Read phải được dọn sạch, biến thành slot trống.
                slots[readIndex].Clear(); 
            }
            // Nhích lên một slot để chuẩn bị đón món tiếp theo. Vòng lặp loop cho đến hết tầng.
            writeIndex++; // Tăng index lên 
        } 
    }

    public void CancelReservation(List<int> reservedIndices)
    {
        foreach(int i in reservedIndices) 
        {
            if(i >= 0 && i < maxSlots && slots[i].State == SlotState.Reserved)
            {
                slots[i].Clear();
            }
        }
    }

    // Truyền vào int slotIndex: Vị trí của  ô hiện tại đang muốn đưa item vào.
    // Index tầng dưới = Index hiện tại - maxItemPerLayer (Tính từ dưới lên, tầng trệt first)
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
            // Nếu cái ô ngay bên dưới vẫn trống rỗng, thì vòng lặp while sẽ tiếp tục trừ tiếp
            // maxItemPerLayer để nhảy xuống kiểm tra cái ô ở tầng thấp hơn nữa.
            // Cứ thế cho đến khi chạm đáy đất (index < 0) thì thoát vòng while.
            currentSlotBelowIndex -= maxItemPerLayer;
        } // Thoát vòng lặp 
        return heightOffset;
    }

    // QUERY
    // Trả về số lượng những ItemStack hợp lệ trong List đã Reserve readIndex;
    public int GetCountOfValidItem(ItemData itemData) =>
        slots.Count(s => s.ItemStack != null &&
        s.ItemStack.ItemData == itemData && s.State == SlotState.Occupied);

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

}

