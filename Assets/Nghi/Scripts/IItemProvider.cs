using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IItemProvider : IItemContainer
{
    bool TryTake(IActor actor, int amount);
    // Tách item theo đúng loại itemData chỉ định ra khỏi container.
    // Bên gọi phải biết mình muốn lấy loại gì — không để provider tự quyết.
    List<ItemStack> DetachSpecificItem(ItemData itemData, int amount);

    bool HasItem(ItemData itemData);
}


