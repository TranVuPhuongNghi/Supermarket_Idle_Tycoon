//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//// Thằng ItemStack (đứa gửi) điền số vào.
////Thằng Handler(đứa nhận) mở tờ giấy structSlot ra đọc và áp dụng.
//public struct GlobalStructs // Đây là cái vé chứa thông tin cho các vật cần bay tới một structSlot
//{
//    public Transform parent;        // Tầng nào? Thằng cha của món đồ
//    public Vector3 localPosition;   // Tọa độ nào trong tầng đó? Vị trí tọa độ cục bộ của ItemStack
//    // null nếu bay vào tay Player
//    public ShelfLevelConfig config; // Nếu bay vào Kệ thì cái này có data
//    // null nếu bay vào tay Player
//    public ItemData itemDataOfLayer;// Dành cho Kệ (có thể null)

//    public int index;               // Dành cho Tay/List
//    public float customScale;       // Scale tùy chỉnh khi không có config

//    // Constructor nhanh gọn lẹ dành riêng cho mấy thằng thích bay tự do như Tiền
//    public GlobalStructs(Transform _parent, Vector3 _localPos, float _customScale)
//    {
//        parent = _parent;
//        localPosition = _localPos;
//        config = null;
//        itemDataOfLayer = null;
//        index = 0;
//        customScale = _customScale;
//    }

//    public void ApplyToTransform(Transform target)
//    {
//        target.SetParent(parent, false);
//        target.localPosition = localPosition;

//        // Chỉ áp dụng xoay/scale nếu có config (dành cho Kệ)
//        if (config != null)
//        {
//            target.localRotation = Quaternion.Euler(itemDataOfLayer.itemRotation);
//            target.localScale = Vector3.one * config.itemScale;
//        }else
//        {
//            // Cho Player
//            target.localRotation = Quaternion.identity;
//            target.localScale = Vector3.one * (customScale > 0 ? customScale : 20f);
//        }
        
//    }
//}

//// GlobalStruct là "Tờ Giấy Ghi Chú" (Dữ liệu),
//// còn ItemStack là "Con Người Thật" (Component trên GameObject).

///*
// Vì mỗi khi nói về một "Slot" (chỗ ngồi), cưng luôn cần cả 2 thông tin: 
//Ở đâu (Parent) và Vị trí nào (LocalPos). 
//Nếu không có Struct, mỗi hàm của cưng sẽ phải có tận 2 cái out (out Transform, out Vector3)

//Struct vs Class: Trong trường hợp này, ShelfSlot chỉ là dữ liệu nhỏ, dùng xong rồi bỏ, 
//dùng Struct sẽ giúp bộ nhớ máy tính (RAM) xử lý nhanh hơn Class rất nhiều.
// */
