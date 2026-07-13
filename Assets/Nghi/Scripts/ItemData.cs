using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ScriptableObject để định nghĩa thông tin mỗi loại item
[CreateAssetMenu(menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;        // Tên của item
    public GameObject itemPrefab; // Prefab đại diện cho item để spawn trong game
    public Sprite itemIcon;       // Icon hiển thị trong UI
    public int itemID; // ID để phân biệt

    [Header("Visual")]
    // Rotation của cả cái kệ
    public Vector3 shelfRotation;
    // Rotation của chỉ một ItemStack, mỗi ItemStack
    public Vector3 itemRotation;
    // Rotation của VisualParent, VisualParent này là parent chứa tất cả các ItemStack được Spawn ra trên kệ
    public Vector3 visualParentPosition;
    public float itemDefaultScale;
    // Cache height sau khi đã tính đúng theo itemRotation + itemDefaultScale,
    // tránh đo lại nhiều lần gây tốn hiệu năng.
    private float cachedHeight = -1f;
    [SerializeField] private float manualHeightOverride = 0f;

    public float GetCalculatedHeight()
    {
        if (manualHeightOverride > 0f) { return manualHeightOverride * itemDefaultScale; }

        if (cachedHeight > 0f) return cachedHeight;

        if (itemPrefab == null) { return 0.2f; }

        float rawRotatedHeight = CalculateRotatedHeight(itemPrefab, Quaternion.Euler(itemRotation));

        if (rawRotatedHeight <= 0) rawRotatedHeight = 0.2f;
  
        cachedHeight = rawRotatedHeight * itemDefaultScale;

        Debug.Log($"[ItemData Cache] Loại hàng {itemName} có chiều cao chính xác là: {cachedHeight}");
        return cachedHeight;
    }

    // 1. Lấy bounds cục bộ(local, CHƯA xoay) của từng mesh con(mf.sharedMesh.bounds).
    // 2. Quy 8 góc của bounds đó về không gian local của ROOT prefab
    //    (owner.TransformPoint -> prefab.transform.InverseTransformPoint),
    //    giữ nguyên mọi rotation/position lồng nhau của các con bên trong.
    // 3. Áp "rotation" (chính là itemRotation) lên các điểm đó — y hệt việc
    //    Runtime gán transform.localRotation cho ROOT của ItemStack.
    // 4. Lấy khoảng cách Y lớn nhất trừ nhỏ nhất = chiều cao thật sau khi xoay.
    //
    // Nhờ vậy 2 item cùng model nhưng itemRotation khác nhau (VD: đứng thẳng vs nằm ngang)
    // sẽ cho ra 2 giá trị height khác nhau, đúng như hình dạng thật của chúng.
    private static float CalculateRotatedHeight(GameObject prefab, Quaternion rotation)
    {
        List<Bounds> localBoundsList = new List<Bounds>();
        List<Transform> ownerTransforms = new List<Transform>();

        MeshFilter[] meshFilters = prefab.GetComponentsInChildren<MeshFilter>();
        foreach (MeshFilter mf in meshFilters)
        {
            if (mf.sharedMesh == null) continue;
            localBoundsList.Add(mf.sharedMesh.bounds);
            ownerTransforms.Add(mf.transform);
        }

        // Không có mesh nào (VD: item chỉ có Collider) → dùng Collider làm cứu cánh.
        if (localBoundsList.Count == 0)
        {
            Collider[] colliders = prefab.GetComponentsInChildren<Collider>();
            foreach (Collider col in colliders)
            {
                // Xấp xỉ bounds của Collider quanh chính transform của nó để dùng làm local bounds.
                Bounds approxLocalBounds = new Bounds(Vector3.zero, col.bounds.size);
                localBoundsList.Add(approxLocalBounds);
                ownerTransforms.Add(col.transform);
            }
        }

        if (localBoundsList.Count == 0) return 0f;

        float minY = float.MaxValue;
        float maxY = float.MinValue;

        for (int b = 0; b < localBoundsList.Count; b++)
        {
            Bounds bounds = localBoundsList[b];
            Transform owner = ownerTransforms[b];

            Vector3 center = bounds.center;
            Vector3 extents = bounds.extents;

            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        Vector3 corner = center + Vector3.Scale(extents, new Vector3(sx, sy, sz));

                        // Local-space của mesh con → local-space của ROOT prefab.
                        Vector3 worldPoint = owner.TransformPoint(corner);
                        Vector3 rootLocalPoint = prefab.transform.InverseTransformPoint(worldPoint);

                        // Áp itemRotation lên điểm đó, y hệt Runtime.
                        Vector3 rotatedPoint = rotation * rootLocalPoint;

                        if (rotatedPoint.y < minY) minY = rotatedPoint.y;
                        if (rotatedPoint.y > maxY) maxY = rotatedPoint.y;
                    }
        }

        return maxY - minY;
    }

    public override bool Equals(object obj)
    {
        if (obj == null || !(obj is ItemData)) return false;

        ItemData result = (ItemData) obj;
        return this.itemID == result.itemID;
    }

    // 2. Dạy máy tính cách tạo ra "mã băm" dựa trên ID
    // HashSet dùng cái này để tìm vị trí của item cực nhanh
    public override int GetHashCode()
    {
        return itemID.GetHashCode();
    }
}


