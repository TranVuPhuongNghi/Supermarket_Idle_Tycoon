using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransferSystem : MonoBehaviour
{
    [SerializeField] private float delayPerInteraction = 0.2f;
    [SerializeField] private int itemPerInteraction = 1;

    private WaitForSeconds waitDelay;

    private void Awake()
    {
        waitDelay = new WaitForSeconds(delayPerInteraction);
    }

    // Tự động tìm loại item phù hợp và chuyển, MỘT amount áp dụng cho MỌI loại tìm thấy.
    // Dùng cho Refill (Holder -> Shelf).
    public bool TransferItems(IItemProvider provider, IItemReceiver receiver, IActor actor, int amount)
    {
        if(provider == null || receiver == null) return false;  

        if (receiver.IsFull)
        {
            Debug.Log("Quầy/Tay đã đầy, không thể nhận thêm hàng!");
            return false;
        }

        // Kiểm tra xem phía Receiver có đồng ý cho nạp hàng không
        if (!receiver.TryRefill(actor, amount)) return false;
        // Tìm danh sách loại item provider có mà receiver chịu nhận
        List<ItemData> transferableTypes = HandleAcceptableItemData(provider, receiver);

        if(transferableTypes == null || transferableTypes.Count == 0)
        {
            Debug.Log("[TransferSystem] Không có loại item nào khớp giữa Provider và Receiver!");
            return false;
        }

        StartCoroutine(TransferRoutine(provider, receiver, transferableTypes, amount));
        return true;
    }

    public IEnumerator TransferRoutine
        (IItemProvider provider, IItemReceiver receiver, List<ItemData> transferableTypes, int amount)
    {
        foreach(ItemData itemType in transferableTypes)
        {
            // Chờ đợt hàng này bay xong (nếu có nhiều loại) rồi mới qua loại tiếp theo
            yield return StartCoroutine(TransferSpecificType(provider, receiver, itemType, amount));
        }
    }

    //public bool TransferMultipleItemTypes(IItemProvider provider, IItemReceiver receiver, IActor actor, 
    //    Dictionary<ItemData, int> perTypeAmount)
    //{
    //    if (provider == null || receiver == null || perTypeAmount.Count == 0) return false;

    //    if (receiver.IsFull)
    //    {
    //        Debug.Log("Quầy/Tay đã đầy, không thể nhận thêm hàng!");
    //        return false;
    //    }
    //    // Check xem actor có quyền refill không (để tạm số lượng là 1 để check quyền chung).
    //    if (!receiver.TryRefill(actor, 1)) return false;

    //    StartCoroutine(TransferMultipleItemTypesRoutine(provider, receiver, perTypeAmount));
    //    return true;
    //}

    //private IEnumerator TransferMultipleItemTypesRoutine(IItemProvider provider, IItemReceiver receiver, 
    //    Dictionary<ItemData, int> perTypeAmount)
    //{
    //    // Duyệt qua từng dòng của đơn hàng ([Key] - Value, ví dụ: [Apple] - 5)
    //    foreach (KeyValuePair<ItemData, int> entry in perTypeAmount)
    //    {
    //        if (entry.Key == null || entry.Value <= 0) continue;

    //        if(!receiver.AcceptItemTypeOrNot(entry.Key)) continue;

    //        yield return StartCoroutine(TransferSpecificType(provider, receiver, entry.Key, entry.Value));
    //    }
    //}

    public bool TransferRoundRobin(List<TakeLane> lanes, IItemReceiver receiver, IActor actor, 
        Dictionary<ItemData, int> remainingDemand = null, Action OnCompleted = null)
    {
        if (lanes == null || lanes.Count == 0 || receiver == null)
        {
            OnCompleted?.Invoke(); return false;
        }

        if (receiver.IsFull) { OnCompleted?.Invoke(); return false; }

        if (!receiver.TryRefill(actor, 1)) { OnCompleted?.Invoke(); return false;}

        StartCoroutine(RoundRobinTakeRoutine(lanes, receiver, remainingDemand, OnCompleted));
        return true;
    }

    private IEnumerator RoundRobinTakeRoutine(List<TakeLane> lanes, IItemReceiver receiver, 
        Dictionary<ItemData, int> remainingDemand, Action Oncompleted)
    {
        // Hàng đợi xoay vòng: lane đang xử lý luôn ở đầu, lấy xong 1 món thì xếp về cuối
        // hàng đợi để chờ tới lượt tiếp theo 
        List<TakeLane> rotation = new List<TakeLane>(lanes);

        while (rotation.Count > 0 && !receiver.IsFull)
        {
            TakeLane currentLane = rotation[0];
            rotation.RemoveAt(0);

            // Kiểm tra xem nhu cầu của loại Item này đã về 0 chưa
            if (remainingDemand != null &&
                remainingDemand.TryGetValue(currentLane.ItemData, out int remaining) &&
                remaining <= 0)
            {
                rotation.RemoveAll(lane => lane.ItemData == currentLane.ItemData);
                continue;
            }

            bool sentOne = TryFlyOneItem(currentLane.Provider, receiver, currentLane.ItemData);

            if (sentOne)
            {
                if (remainingDemand != null && remainingDemand.ContainsKey(currentLane.ItemData))
                {
                    remainingDemand[currentLane.ItemData]--; // Trừ đi nhu cầu sau khi lấy thành công
                }

                rotation.Add(currentLane); // Xếp lane này về cuối hàng đợi, chờ đủ 1 vòng
                yield return waitDelay;    // Giữ hiệu ứng bay tuần tự từng món, không rối mắt
            }
            // Lane hết hàng / không còn được nhận nữa → loại hẳn khỏi vòng xoay,
            // KHÔNG add lại — capacity dư tự động dồn cho các lane còn lại ở vòng sau.
        }
        Oncompleted?.Invoke();
    }

    // Lấy VÀ bắt đầu bay đúng 1 item loại "itemData" từ "provider" tới "receiver".
    // Trả về false nếu không thể (hết hàng, receiver không nhận, hết slot) — đây là hoạt
    // động bình thường khi 1 lane tự nhiên cạn hàng, không cần log ồn ào.
    private bool TryFlyOneItem(IItemProvider provider, IItemReceiver receiver, ItemData itemData)
    {
        if (receiver.IsFull) return false;
        if (!receiver.AcceptItemTypeOrNot(itemData)) return false;
        if (!receiver.TryReserveSlot(itemData, 1, out List<int> reservedSlotIndices)) return false;

        List<ItemStack> itemToFly = provider.DetachSpecificItem(itemData, 1);
        if (itemToFly == null || itemToFly.Count == 0)
        {
            receiver.CancelReservation(reservedSlotIndices);
            return false;
        }

        int slotIndex = reservedSlotIndices[0];
        ItemStack itemStack = itemToFly[0];

        BaseFlyDestination destination = receiver.GetFlyDestination(slotIndex, itemStack.ItemData);
        if (destination == null)
        {
            Debug.LogError($"[TransferSystem] Không lấy được destination cho slot {slotIndex}!");
            receiver.CancelReservation(new List<int> { slotIndex });
            return false;
        }

        Action<FlyingObject> onArrived = arrivedObj =>
        {
            if (arrivedObj is ItemStack arrivedItemStack)
                receiver.CommitItem(slotIndex, arrivedItemStack);
        };

        IFlyArrivalHandler handler = new ItemArrivalHandler<ItemStack>(destination, onArrived);
        itemStack.FlyTo(destination, handler);

        return true;
    }

    private IEnumerator TransferSpecificType
        (IItemProvider provider, IItemReceiver receiver, ItemData itemData, int amount)
    {
        // Đặt chỗ ở Receiver 
        if (!receiver.TryReserveSlot(itemData, amount, out List<int> reservedSlotIndices))
            yield break;

        // Tách hàng thật từ kho của Provider 
        List<ItemStack> itemToFly = provider.DetachSpecificItem(itemData, amount);
        // Nếu take hàng ra thấy trống rỗng (provider báo có hàng nhưng thực chất lúc Take không có)
        if (itemToFly == null || itemToFly.Count <= 0)
        {
            receiver.CancelReservation(reservedSlotIndices);

            Debug.LogWarning("[TransferSystem] Provider không có hàng để giao!");
            yield break;
        }
        // Tính toán số lượng thực tế. Lấy giá trị nhỏ nhất giữa số hàng take được và số slot đặt được.
        int actualCount = Mathf.Min(itemToFly.Count, reservedSlotIndices.Count);

        // Nếu số item lấy được ít hơn số slot đã reserve, hủy phần thừa để tránh kẹt reservation.
        if(itemToFly.Count < reservedSlotIndices.Count)
        {
            // Lọc ra những slot dư thừa không có hàng bay tới,
            // và hủy đặt chỗ để giải phóng Slot cho các giao dịch khác.
            List<int> unusedIndices = reservedSlotIndices.GetRange(actualCount, reservedSlotIndices.Count - actualCount);
            receiver.CancelReservation(unusedIndices);
        }

        for (int i = 0; i < actualCount; i++)
        {
            int capturedSlotIndex = reservedSlotIndices[i];

            ItemStack capturedItemStack = itemToFly[i];

            IItemReceiver capturedReceiver = receiver;

            // Tính trước toàn bộ destination TRƯỚC KHI bất kỳ item nào bắt đầu bay,
            // để chiều cao (spacing) được tính dựa trên đúng trạng thái reservation ban đầu.
            BaseFlyDestination destination = 
                receiver.GetFlyDestination(capturedSlotIndex, capturedItemStack.ItemData);

            if (destination == null)
            {
                Debug.LogError($"[TransferSystem] Không lấy được destination cho slot {capturedSlotIndex}!");
                continue;
            }

            Action<FlyingObject> onArrived = arrivedObj =>
            {
                if (arrivedObj is ItemStack arrivedItemStack)
                {
                    capturedReceiver.CommitItem(capturedSlotIndex, arrivedItemStack);
                }
            };
            
            IFlyArrivalHandler handler = new ItemArrivalHandler<ItemStack>(destination, onArrived);

            capturedItemStack.FlyTo(destination, handler);

            yield return waitDelay;
        }
    }

    // Tìm danh sách loại itemData provider đang có và trả về những ItemData mà receiver chịu nhận.
    // HandleAcceptableItemData() KHÔNG BAO GIỜ trả về null, kể cả khi rỗng, chỉ có thể trả về
    // list RỖNG khi không có loại nào khớp/còn chỗ. Bên gọi phải check Count == 0.
    private List<ItemData> HandleAcceptableItemData(IItemProvider provider, IItemReceiver receiver)
    {
        List<ItemData> result = new List<ItemData>();
        // Danh sách các ItemData không trùng lặp mà provider cung cấp 
        HashSet<ItemData> providerItemDataTypes = provider is PlayerItemHolder holder ? 
            holder.GetCurrentItemDataTypes() : provider.GetAcceptedItemTypes();

        if (providerItemDataTypes == null || providerItemDataTypes.Count == 0) return result;
        // Lọc qua receiver, lấy ra những ItemData mà Receiver chấp nhận 
        HashSet<ItemData> receiverAcceptedItemDataTypes = receiver.GetAcceptedItemTypes();
        // Duyệt qua mảng của Provider để lọc ra những ItemData hợp lệ với yêu cầu của Receiver 
        foreach(ItemData itemType in providerItemDataTypes)
        {
            if (itemType == null) continue;
            // Kiểm tra xem bên nhận hàng có chịu nhận loại ItemData này không 
            // Truyền từng ItemData của Provider đang có vào để check 
            bool receiverAcceptType = receiverAcceptedItemDataTypes == null || 
                receiver.AcceptItemTypeOrNot(itemType);

            if (receiverAcceptType) result.Add(itemType);
        }
        return result;
    }
}


