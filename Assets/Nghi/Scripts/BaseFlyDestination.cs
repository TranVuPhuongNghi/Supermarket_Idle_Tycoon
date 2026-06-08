using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Chiếc vé máy bay tối giản: Chỉ cần biết Cha là ai, và Tọa độ nội bộ là gì
public abstract class BaseFlyDestination 
{
    public Transform Parent { get; protected set; }
    public Vector3 LocalPosition { get; protected set; }

    public BaseFlyDestination(Transform _parent, Vector3 _localPos)
    {
        Parent = _parent;
        LocalPosition = _localPos;
    }
    // Mỗi loại Đích tự quyết định xem khi Vật thể bay đáp xuống
    // thì setup Ngoại hình (Scale/Rotation) thế nào
    public abstract void SetupOnArrive(Transform targetTransform);
}
