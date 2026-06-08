using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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

    [Header("Layout")]
    public ShelfInfoData shelfInfoData;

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


