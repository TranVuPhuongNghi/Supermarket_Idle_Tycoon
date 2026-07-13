using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Interface cho tất cả loại kệ (Warehouse + Shop)
public interface IShelf_Refill : IItemProvider, IItemReceiver, IShelfSetUp
{
    bool NeedRefill { get; }
    int AvailableVisualCount { get; }
    int StorageCount { get; }

    void RequestRefill();   // Thông báo khi cần hàng
    event Action<IShelf_Refill> OnShelfNeedRefill;  // Nếu cần Refill thì làm gì? 

    bool CanActorTake(IActor actor);
    bool CanActorRefill(IActor actor);
}

public interface IShelfSetUp
{
    void SetShelfLayoutInfo(ShelfInfoData shelfInfoData);
    void ApplyRotation(Vector3 rotation);
}
