using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class FlyingObject : MonoBehaviour
{
    [Header("Flying Settings")]
    [SerializeField] private float flyDuration = 0.5f;
    [SerializeField] private float parabolHeight = 1f;
    //[SerializeField] private float rotationSpeed = 720f;

    private Transform target;       // Đích đến (vật thể mục tiêu)
    private Vector3 localOffset;    // Khoảng cách lệch so với tâm của đích (vị trí structSlot đã đặt trước)

    private Vector3 startPos;       // Vị trí lúc bắt đầu cất cánh
    private float timer;

    protected bool isFlying = false;// Cờ kiểm tra đang bay hay đứng yên

    public bool IsFlying => isFlying;// Cho phép bên ngoài xem (read-only) trạng thái bay

    private IFlyArrivalHandler iHandler;
    private BaseFlyDestination flyDestination;

    public void FlyTo(BaseFlyDestination destination, IFlyArrivalHandler _iHandler)
    {
        transform.SetParent(null);
        flyDestination = destination;
        this.iHandler = _iHandler;// Ghi lại số điện thoại của khách để giao xong thì alo báo cáo.

        startPos = transform.position;  // Ghi nhớ điểm xuất phát hiện tại (World Position) vào sổ 
        timer = 0f;                     // Reset đồng hồ về 0
        isFlying = true;                // Bật cờ cho phép Update chạy logic bay

        OnFlyStart();                   // Hook để các lớp con (như Money) làm gì đó khi bắt đầu bay
    }

    private void Update()
    {
        if (!isFlying) return;      // Nếu không bay thì nghỉ khỏe, đỡ tốn CPU

        if (flyDestination == null || flyDestination.Parent == null)
        { isFlying = false; HandleCleanUp(); return; }

        timer += Time.deltaTime;    // Bắt đầu cộng dồn thời gian thực trôi qua mỗi khung hình

        float t = timer / flyDuration;// Tính tiến độ (0 đến 1)
        t = Mathf.Clamp01(t);       // Đảm bảo t không bao giờ vượt quá 1 (100%)
        float smoothT = Mathf.SmoothStep(0, 1, t);

        Vector3 targetWorld = flyDestination.Parent.TransformPoint(flyDestination.LocalPosition);

        Vector3 pos = Vector3.Lerp(startPos, targetWorld, smoothT);

        float acr = Mathf.Sin(t * Mathf.PI) * parabolHeight;
        pos.y += acr;   // Cộng thêm độ cao vào trục Y

        transform.position = pos; // Cập nhật vị trí cho vật thể

        OnFlying(t); // Hook: Cho lớp con biết đang bay được bao nhiêu % rồi

        if (t >= 1)
        {
            transform.position = targetWorld; // Đích này phải là GPS World cho Shipper biết đường
            isFlying = false; // Dừng bay, bay tới đích rồi thì không bay nữa 
            OnFlyEnd();
            // Thực hiện setup cha con, scale, rotation ngay khi vừa chạm đích
            flyDestination.SetupOnArrive(transform);

            iHandler?.OnArrived(this); // Gọi Callback báo cho bên ngoài là đã bay tới đích rồi

            HandleCleanUp(); // Dọn dẹp 
        }
    }

    protected virtual void OnFlyStart() { }

    protected virtual void OnFlying(float progress) { }

    protected virtual void OnFlyEnd() { }

    protected virtual void HandleCleanUp() { }
}
