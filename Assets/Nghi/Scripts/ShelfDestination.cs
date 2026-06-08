using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Đích đến dành riêng cho Kệ Hàng (Có Config, có Rotation)
public class ShelfDestination : BaseFlyDestination
{
    private ShelfLevelConfig config; 
    private ItemData itemData;

    public ShelfDestination(Transform _parent, Vector3 _localPos, 
        ShelfLevelConfig _config, ItemData _itemData) : base(_parent, _localPos)
    {
        config = _config;
        itemData = _itemData;
    }

    public override void SetupOnArrive(Transform targetTransform)
    {
        targetTransform.SetParent(Parent, false);
        targetTransform.localPosition = LocalPosition;

        if (config != null)
        {
            targetTransform.localScale = Vector3.one * config.itemScale;
        }

        if(itemData != null)
        {
            targetTransform.localRotation = Quaternion.Euler(itemData.itemRotation);
        }
    }
}
