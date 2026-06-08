//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//// ShelfItem chịu trách nhiệm bay ItemStack đến kệ và thêm ItemStack vào kệ khi đến nơi
//// Kế thừa từ FlyingObject để sử dụng chức năng bay parabol
//// Khi bay đến kệ sẽ gọi hàm AddToShelf để thêm ItemStack vào kệ
//// Sau đó sẽ tự hủy bản thân để giải phóng tài nguyên vì cái ShelfItem này chỉ đại diện cho
//// quá trình bay của ItemStack đến kệ, chứ không phải là đại diện cho ItemStack trong kho
//// Cái đại diện cho ItemStack trong kho sẽ là ItemStorage và ItemVisualizer của WarehouseShelf,
//// Đây chỉ là một cái "Object trung gian" đại diện cho hình ảnh món hàng đang bay từ Staff
//// tới cái Kệ thôi. Khi nó chạm vào cái Kệ, nó làm xong nhiệm vụ "báo cáo" (AddToShelf)
//// là nó bị tiêu diệt ngay lập tức (Destroy(gameObject) trong HandleCleanUp).
//// Vì sau khi ShelfItem biến mất, cái kệ sẽ tự sinh ra một cái Visual mới
//// (thông qua itemVisualizer.SpawnItemVisual) nằm cố định trên kệ.

//// Sử dụng trong WarehouseStaff khi spawn ItemStack bay đến WarehouseShelf
//public class ShelfItem : FlyingObject
//{
//    // Đây là những ItemStack từ WarehouseStaff bay đến WarehouseShelf
//    // nên sẽ cần tham chiếu đến ItemStorage và ItemVisualizer của WarehouseShelf
//    // để thêm ItemStack vào kho và hiển thị visual
//    private ItemStorage itemStorage;
//    private ItemVisualizer itemVisualizer;
//    private int itemAmount;

//    private GlobalStructs globalStructs;

//    public void FlyToShelf(ShelfContainer shelfContainer, GlobalStructs reservedSlot)
//    {
//        //(Gán biến): Món hàng lấy thông tin "địa chỉ kho" và "địa chỉ kệ"
//        //từ thằng shelfContainer bỏ vào túi của mình.

//        //Là để món hàng biết: "À, khi mình bay tới nơi, mình phải báo danh vào cái Sổ quản lý
//        //số lượng (Storage) của cái kệ này".
//        itemStorage = shelfContainer.ItemStorage;
//        // Là để món hàng biết: "Khi mình tới nơi, mình phải báo cho cái Ông sắp xếp hình ảnh
//        // (Visualizer) để ổng hiện hình mình lên đúng vị trí trên kệ".
//        itemVisualizer = shelfContainer.ItemVisualizer;
//        this.globalStructs = reservedSlot;  // Nhận vé từ Staff, Lưu cái vé vào túi 
//        // Lấy số đang có + số đang bay
//        // (đã trừ 1 vì thằng này chính là đứa cuối cùng vừa được Reserve)
//        int assignedIndex = itemVisualizer.VisualCount + (itemVisualizer.ReservedCount - 1);

//        // Cái thằng handler này chính là "Thư ký riêng" của món hàng. Nhiệm vụ của nó là đợi đến khi
//        // món hàng bay "cạch" một phát vào kệ (khi kết thúc quá trình FlyTo),
//        // nó sẽ thực hiện các lệnh sau:

//        // Gọi itemStorage.Add(1) để tăng số lượng hàng trong kho của kệ.

//        // Gọi itemVisualizer.AddVisual(...) để gắn món hàng vào đúng vị trí 3D trên kệ.

//        // => Nếu cưng không có 2 dòng gán đó: Thằng handler sẽ bị "mù".Nó không biết cái kho nào
//        // mà cộng thêm hàng, cũng không biết cái kệ nào mà đứng vào.Kết quả là hàng bay tới nơi
//        // xong... biến mất tiêu hoặc đứng im tại chỗ như người mất hồn vậy đó!
//        var handler = new ShelfItemHandler(itemStorage, itemVisualizer, globalStructs, assignedIndex);

//        // BẮT BUỘC: Cắt đứt quan hệ với Staff/Cart ngay lập tức để không bị trôi theo Staff
//        transform.SetParent(null);

//        // Gọi hàm bay của class cha (FlyingObject)
//        // Dùng localPosition và parent từ cái structSlot đã đặt gạch
//        // Móc túi lấy dữ liệu từ cái vé đó ra để ném vào hàm FlyTo của lớp cha.
//        // Thằng ShelfItem lôi từ vé ra để biết mình phải bay về đâu. (Người thực thi).
//        //FlyTo(globalStructs.parent, globalStructs.localPosition, handler);
//    }

//    protected override void HandleCleanUp()
//    {
//        // Chạm kệ xong là biến mất ngay, vì Handler đã Spawn hàng thật rồi
//        //Destroy(gameObject);
//    }
//}

///*
//ItemStack: Chỉ quan tâm đến PlayerItemHolder. Nó chỉ cần biết thằng nào đang cầm nó là đủ.

//ShelfItem: Nó phải "gánh" trên vai trọng trách nặng nề hơn. Nó cần:

//ItemStorage: Để cộng số lượng vào kho của cái kệ (Logic).

//ItemVisualizer: Để bảo cái kệ "Ê, tao tới nơi rồi, hiện hình món hàng lên đi!" (Visual).

//itemAmount: Để biết nó đang mang bao nhiêu món (để cộng cho đúng).

//Chế ví dụ cho dễ hiểu: > * ItemStack giống như cưng đi mua trà sữa cầm về nhà, cưng giữ cái ly đó luôn.

//ShelfItem giống như anh shipper giao thùng hàng tới kho. Anh shipper giao xong, ký tên vào sổ (AddToShelf), rồi ảnh... biến mất (Destroy) để đi giao đơn khác, chứ ảnh đâu có ở lại trong kho của cưng luôn đâu?
// */
