using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FreeFlyDestination : BaseFlyDestination
{
    private float customScale;
    public FreeFlyDestination(Transform _parent, Vector3 _localPos, float _customScale) : base(_parent, _localPos)
    {
        customScale = _customScale;
    }

    public override void SetupOnArrive(Transform targetTransform)
    {
        targetTransform.SetParent(Parent, false);
        targetTransform.localPosition = LocalPosition;
        targetTransform.localRotation = Quaternion.identity;
        targetTransform.localScale = Vector3.one * customScale;
    }
}
