using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IItemContainer
{
    ItemData ItemData { get; } // null → nhận tất cả (ví dụ: tay Player)

    bool IsFull { get; }
    bool IsEmpty { get; }
    Transform RootTransform { get; }

    // Property ItemData (1 loại) → thay bằng AcceptedItemTypes (tập hợp)
    bool AcceptItemTypeOrNot(ItemData itemData); // Kiểm tra container có chấp nhận loại item này không.
    // GetAcceptedItemTypes() trả về HashSet → Shelf đa tầng trả về nhiều loại. 
    // Trả về tất cả loại item container này có thể chứa.
    // null = không giới hạn (PlayerHolder).
    HashSet<ItemData> GetAcceptedItemTypes();
}
