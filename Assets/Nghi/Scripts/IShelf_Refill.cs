using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Interface cho tất cả loại kệ (Warehouse + Shop)

public enum ShelfRole { Warehouse, Shop }

public interface IShelf_Refill : IItemProvider, IItemReceiver, IShelfSetUp
{
    ShelfRole Role { get; }
    bool NeedRefill { get; }
    int AvailableVisualCount { get; }
    int StorageCount { get; }

    void RequestRefill();   // Thông báo khi cần hàng
    event Action<IShelf_Refill> OnShelfNeedRefill;  // Nếu cần Refill thì làm gì? 

    bool CanActorTake(IActor actor);
    bool CanActorRefill(IActor actor);
    // Trả về số slot còn TRỐNG dành riêng cho loại itemData cụ thể (0 nếu kệ không có
    // layer nào chứa loại này, hoặc layer đó đã đầy). ShelfRegistry dùng hàm này để
    // biết CHÍNH XÁC mỗi ShopShelf còn thiếu bao nhiêu của từng loại.
    int GetAvailableSlotCountForEachType(ItemData itemData);
}

public interface IShelfSetUp
{
    void SetShelfLayoutInfo(ShelfInfoData shelfInfoData);
    void ApplyRotation(Vector3 rotation);
}
