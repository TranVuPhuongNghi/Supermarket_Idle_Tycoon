using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemStack : FlyingObject
{
    [SerializeField] private ItemData itemData;

    public ItemData ItemData => itemData;

    private float fallBackHeight = 0.1f;

    public float GetItemHeight
    {
        get
        {
            if (itemData != null)
            {
                return itemData.GetCalculatedHeight();
            }
            return fallBackHeight;
        }
    }

    private void Awake()
    {
        float rawHeight = 0.1f;
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            rawHeight = meshRenderer.bounds.size.y;
        }

        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            rawHeight = collider.bounds.size.y;
        }

        float currentScaleY = transform.localScale.y;
        if (currentScaleY == 0) currentScaleY = 1f;

        float targetScale = itemData != null ? itemData.itemDefaultScale : 1f;

        fallBackHeight = (rawHeight / currentScaleY); //* targetScale;
        Debug.Log($"[ItemStack] {gameObject.name} - Chiều cao thô: {rawHeight}, Chiều cao sau Scale ({targetScale}): {GetItemHeight}");
    }

    public void FlyToDestination(BaseFlyDestination destination, IFlyArrivalHandler arrivalHandler)
    {
        // Gọi hàm bay của lớp cha FlyingObject
        base.FlyTo(destination, arrivalHandler);
    }

    protected override void HandleCleanUp()
    {

    }
}


