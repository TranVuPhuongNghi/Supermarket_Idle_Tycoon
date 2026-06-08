using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//Kệ hàng trong kho - chứa items và quản lý số lượng

// Script này để đăng ký sự kiện khi số lượng ItemStack thay đổi trong ItemStorage
// Và gửi yêu cầu refill đến WarehouseStaffManager khi cần thiết
// Đồng thời cung cấp các hàm để lấy item từ kệ và gửi item đến Player

//WarehouseShelf chỉ quyết định item nào được lấy

// Có cần phải làm Inventory không?
// Không cần thiết trong trường hợp này
// Vì WarehouseShelf chỉ quản lý số lượng item và hiển thị item trên kệ
// Không cần phải quản lý nhiều loại item khác nhau như trong Inventory
// Vậy khi nào cần làm Inventory?
// Khi cần quản lý nhiều loại item khác nhau trong cùng một kho
// Vậy tức khi cần quản lý kho hàng Warehouse chứa nhiều WarehouseShelf chứa các loại item khác nhau
// Thì mới cần làm Inventory để quản lý tất cả các loại item trong kho

// Inventory có khó không? Hay chỉ giống như những script đã làm?
// Cơ bản thì không khó 
// Inventory cũng chỉ là một danh sách các item và số lượng tương ứng
// Cần cung cấp các hàm để thêm, bớt item và kiểm tra số lượng item
// Cũng cần có sự kiện để thông báo khi số lượng item thay đổi
// Tương tự như ItemStorage đã làm
public class WarehouseShelf : ShelfContainer
{
    //[Header("Components")]
    //[SerializeField] private ItemData itemData;

    //[Header("Layout")]
    //[SerializeField] public ShelfInfoData shelfLayoutData;


    // Properties

    public bool isEmpty => itemStorage.IsEmpty;

    protected override void Awake()
    {
        // Gắn rule vào WarehouseShelf 
        rule = new WarehouseShelfRule();
        base.Awake();
    }

    protected override int GetCapacity()
    {
        return GetTotalCapacityFromInfoConfig();
    }

    // Hàm đăng ký sự kiện khi số lượng item thay đổi
    // Tại sao chỗ này cần đăng ký sự kiện chứ không phải là call back Action? 

    // Vì ItemStorage đã định nghĩa sự kiện OnStorageItemAmountChanged
    // Việc đăng ký sự kiện giúp tách biệt rõ ràng giữa bên phát sự kiện (ItemStorage)
    // và bên lắng nghe sự kiện (WarehouseShelf)
    // Bên phát sự kiện ItemStorage không cần biết bên lắng nghe là ai 
    // Chỉ cần phát sự kiện khi số lượng thay đổi và bên lắng nghe sẽ tự động nhận được thông báo

    // Nếu dùng callback Action thì bên phát sự kiện phải biết bên lắng nghe là ai
    // Điều này làm giảm tính linh hoạt và tái sử dụng của ItemStorage

    // Việc đăng ký sự kiện ở OnEnable giúp đảm bảo rằng khi đối tượng WarehouseShelf
    // được kích hoạt thì nó sẽ bắt đầu lắng nghe sự kiện từ ItemStorage
    // Điều này giúp tránh việc bỏ lỡ các sự kiện khi đối tượng bị vô hiệu hóa
    // và sau đó được kích hoạt lại 

    // OnEnable tương đương với Awake? 
    // Không hoàn toàn, Awake được gọi khi đối tượng được khởi tạo lần đầu 
    // Còn OnEnable được gọi mỗi khi đối tượng được kích hoạt 
    // Do đó, nếu đối tượng bị vô hiệu hóa và sau đó được kích hoạt lại
    // OnEnable sẽ được gọi lại

    // Awake -> OnEnable -> Start -> Update -> LateUpdate -> OnDisable -> OnDestroy
    // Hàm này được gọi ở PlayerInteraction 


    //public void SendItemToPlayer(PlayerItemHolder holder)
    //{
    //    // Nếu như kệ đang bị rỗng không còn ItemStack nào để Player lấy nữa 
    //    // Hoặc là Holder của Player đã đầy không thể nhận thêm ItemStack nữa
    //    if (isEmpty || holder.IsFull)
    //    {
    //        return;
    //    }

    //    // Lấy ItemStack từ itemVisualizer ra, trả về ItemStack đó
    //    ItemStack itemStack = itemVisualizer.DetachItemVisual();

    //    if (itemStack == null) { return; }

    //    itemStack.transform.SetParent(null); // Tháo itemStack ra khỏi kệ trước khi gửi cho Player
    //    // Gửi ItemStack đó bay đến holder của Player,
    //    // truyền vào transform của holder để itemStack bay đến đúng vị trí của holder
    //    itemStack.FlyToHolder(holder, holder.transform);
    //}


}
