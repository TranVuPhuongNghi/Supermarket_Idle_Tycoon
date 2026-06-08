using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Handler duy nhất cho mọi loại "bay tới đích"
// Thay vì tạo ShelfItemHandler, ItemStackHandler riêng lẻ
// chỉ cần truyền vào một Action<ItemStack> callback khác nhau là xong

public class ItemArrivalHandler<T> : IFlyArrivalHandler where T : FlyingObject
{
    private readonly BaseFlyDestination destination;
    private readonly System.Action<T> onArrived;

    public ItemArrivalHandler(BaseFlyDestination _destination, System.Action<T> _onArrived)
    {
        destination = _destination;
        onArrived = _onArrived;
    }

    public void OnArrived(FlyingObject obj)
    {
        if(obj is T specificObj)
        {
            // Tự Đích Đến biết cách sắp xếp vị trí/scale mà không cần Handler can thiệp!
            destination.SetupOnArrive(specificObj.transform);
            // Gọi callback trả về đúng kiểu dữ liệu (Không cần GetComponent, không cần ép kiểu nữa)
            onArrived?.Invoke(specificObj);
        }
    }
}



