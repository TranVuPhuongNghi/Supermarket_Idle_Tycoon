using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IShelf_Refill : IItemProvider, IItemReceiver, IShelfSetUp
{
    bool NeedRefill { get; }
    int AvailableVisualCount { get; }
    int StorageCount { get; }

    void RequestRefill();   // La lên khi cần hàng
    event Action<IShelf_Refill> OnShelfNeedRefill; // Nếu cần Refill thì làm gì? 

}

public interface IShelfSetUp
{
    void SetItemData(ItemData itemData);
    void SetShelfLayoutInfo(ShelfInfoData shelfInfoData);
    void ApplyRotation(Vector3 rotation);
}
