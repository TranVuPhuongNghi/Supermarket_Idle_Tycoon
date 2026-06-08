using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IItemContainer
{
    ItemData ItemData { get; } // null → nhận tất cả (ví dụ: tay Player)

    bool IsFull { get; }
    bool IsEmpty { get; }
    Transform RootTransform { get; }
}
