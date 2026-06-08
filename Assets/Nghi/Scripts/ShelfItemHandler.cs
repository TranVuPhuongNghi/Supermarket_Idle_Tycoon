//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class ShelfItemHandler : IFlyArrivalHandler
//{
//    private ItemStorage itemStorage;
//    private ItemVisualizer itemVisualizer;
//    private GlobalStructs slot;
//    private int arrivalIndex; // Dành cho Tay/List để biết là ItemStack nào trong List đã đến
//    public ShelfItemHandler(ItemStorage _itemStorage, ItemVisualizer _itemVisualizer, 
//        GlobalStructs _slot, int _arrivalIndex)
//    {
//        itemStorage = _itemStorage;
//        itemVisualizer = _itemVisualizer;
//        slot = _slot;
//        arrivalIndex = _arrivalIndex; // Lưu lại để lúc tới nơi thì xài
//    }

//    public void OnArrived(FlyingObject obj)
//    {
//        // Kiểm tra xem cái obj đang bay có phải là ItemStack không?
//        ItemStack itemStack = obj.GetComponent<ItemStack>();

//        if (itemStack == null) { Debug.LogError("Flying object không có ItemStack"); return; }

//        //// Gắn cái obj item đó vào parent đã lưu trong structSlot
//        //itemStack.transform.SetParent(structSlot.parent, false);
//        //// Set lại mấy cái chỉ số Pos, Rot, Scale theo đúng thiết lập
//        //itemStack.transform.localPosition = structSlot.localPosition;
//        //itemStack.transform.localRotation = Quaternion.Euler(structSlot.config.itemData.itemRotation);
//        //itemStack.transform.localScale = Vector3.one * structSlot.config.itemScale;

//        /*
//         Tưởng tượng cưng có một cái máy "Sơn Màu". Cái máy đó có một cái khe ghi là (Vật_Cần_Sơn).

//        Cái tên khe cắm là Vật_Cần_Sơn (tương đương với target).

//        Nếu cưng đưa cái Ghế vào -> Máy sơn cái Ghế.

//        Nếu cưng đưa cái Bàn vào -> Máy sơn cái Bàn.

//        Trong code của cưng:

//        Thằng itemStack.transform chính là cái Ghế.

//        Thằng moneyStack.transform chính là cái Bàn.

//        Cưng truyền cái nào vào, thì hàm đó sẽ lấy parent, position, rotation của chính cái đó 
//        để nắn chỉnh.

//        Trong định nghĩa hàm: target là cái tên để mình viết code logic bên trong.

//        Lúc gọi hàm: itemStack.transform là cái đối tượng thực tế mà mình muốn "xử lý".

//        Đặt tên là target (Mục tiêu) là cách đặt tên Trung lập và OOP nhất. Nó có nghĩa là: 
//        "Tao sẽ áp dụng tọa độ lên bất cứ mục tiêu nào mày đưa cho tao".

//        Cưng thích gọi nó là target, obj, hay cai_do_vat_nay trong định nghĩa hàm cũng được, 
//        miễn là lúc gọi cưng đưa đúng cái Transform cưng muốn thay đổi vào là xong!
//         */

//        slot.ApplyToTransform(itemStack.transform);
//        // Add itemStack đó vào List các ItemStack trong ItemVisualizer
//        // Dùng đúng cái Index mình đã giữ từ lúc mới đẻ ra
//        itemVisualizer.AddItemVisualAtSlot(arrivalIndex, itemStack);

//        //itemStorage.Add(1);
//    }
//}
