using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Rule này quy định xem với mỗi loại Shelf thì những loại ActorType nào sẽ được Interact với nó 

// WarehouseShelf thì chỉ WarehouseStaff mới được Refill, chỉ Player và AI ShopStaff mới được Take 

// ShopShelf thì chỉ Player với AI ShopStaff mới được Refill, chỉ Customer mới được Take 

// Dùng Interface để các Strategy Rule của từng loại Shelf có thể Override và đặt Rule cho chính nó 
public interface IShelfRule 
{
    bool CanTake (IActor actor);
    bool CanRefill (IActor actor);
}
