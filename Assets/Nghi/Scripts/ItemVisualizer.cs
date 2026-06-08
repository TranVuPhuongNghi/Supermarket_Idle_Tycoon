using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Progress;

public class ItemVisualizer : MonoBehaviour
{
    [Header("Visual Settings")]
    //[SerializeField] private float rowHeight = 0.3f; // Chiều cao giữa các hàng
    //[SerializeField] private float itemSpacing = 0.3f; // Khoảng cách giữa các item trên cùng hàng
    [SerializeField] private Transform visualParent; // Parent để chứa các item hiển thị

    private ShelfInfoData info;

    private ItemStack[] visualSlot; // Mảng này giờ sẽ được cấp phát đàng hoàng

    // Đây là cái "tủ hồ sơ" của cưng. Nó lưu trữ thông tin của tất cả các tầng kệ.
    private Dictionary<int, Transform> layerRootsDic = new Dictionary<int, Transform>();
    public int VisualCount => (visualSlot != null) ? 
        visualSlot.Count(s => s.ItemData != null) : 0;                                     

    // Khởi tạo kích thước mảng hiển thị đồng bộ với sức chứa của kệ
    public void SetupLayoutInfo(ShelfInfoData _info, int totalCapacity)
    {
        info = _info; 
        layerRootsDic.Clear();
        visualSlot = new ItemStack[totalCapacity]; // Khởi tạo mảng tránh NullReference
    }

    public void ApplyShelfRotationVisualParent(Vector3 rotation)
    {
        if (visualParent != null)
        {
            // Xoay cái mâm đựng quả VISUAL PARENT
            visualParent.localRotation = Quaternion.Euler(rotation);
            Debug.Log($"Visual Parent Shelf Rotation: {rotation}");
        }
    }

    public void AddItemVisualAtSlot(int index, ItemStack itemStack)
    {
        if(visualSlot != null && index >= 0 && index < visualSlot.Length)
        {
            visualSlot[index] = itemStack; // Gán chính xác vật thể vào ô index cố định 
        }
    }

    public bool TryCalculateDestination(int indexOfItemNeedCalculateSlot, out BaseFlyDestination destination)//Nơi sản xuất vé
    {
        destination = null;

        if (info == null) return false;

        int totalCapacityOfLevelsSoFar = 0; // Biến này dùng để cộng dồn sức chứa của từng tầng khi

        for (int indexOfLevel = 0; indexOfLevel < info.configOfEachLevelList.Count; indexOfLevel++)
        {
            var configOfIndexLevel = info.configOfEachLevelList[indexOfLevel];

            int capacityOfEachLevel = configOfIndexLevel.capacity;

            if (indexOfItemNeedCalculateSlot < totalCapacityOfLevelsSoFar + capacityOfEachLevel) // Nếu indexOfItemNeedCalculateSlot nhỏ hơn thì không phải trong tầng đang tính
            {
                int indexInLayer = indexOfItemNeedCalculateSlot - totalCapacityOfLevelsSoFar;

                if (!layerRootsDic.TryGetValue(indexOfLevel, out Transform root))
                {
                    if (configOfIndexLevel.itemData == null)
                    {
                        Debug.LogError($"Layer {indexOfLevel} item = NULL!");
                        return false;   
                    }

                    Debug.Log($"Layer {indexOfLevel} item = {configOfIndexLevel.itemData.itemName}");

                    root = CreateRoot(indexOfLevel, configOfIndexLevel); 
                    layerRootsDic[indexOfLevel] = root;
                }

                // Tính toán vị trí của ItemStack trên kệ
                Vector3 pos = ShelfLayoutCalculator.CalculateItemPosition(
                    indexInLayer,
                    capacityOfEachLevel,
                    configOfIndexLevel.spacingX,
                    configOfIndexLevel.spacingX
                    );

                float baseSpacingY = indexOfLevel * info.layerSpacingY;

                pos.y = baseSpacingY + configOfIndexLevel.offsetY;

                destination = new ShelfDestination(
                    root,
                    pos,
                    configOfIndexLevel,
                    configOfIndexLevel.itemData
                    );

                return true;
            }

            totalCapacityOfLevelsSoFar += capacityOfEachLevel; 
        }
        return false;
    }

    public Transform CreateRoot(int layerIndex, ShelfLevelConfig config)
    {
        ItemData itemData = config.itemData;

        GameObject rootGO = new GameObject($"Root_{itemData.itemName}_{layerIndex}");

        rootGO.transform.SetParent(visualParent, false);

        Vector3 rootPos = (config.overridable) ? rootPos = config.rootOverride 
            : itemData.visualParentPosition;

        rootGO.transform.localPosition = rootPos;
        // Trả về transform của GO root
        return rootGO.transform;
    }

    public List<ItemStack> DetachItemVisualByIndices(List<int> indices)
    {
        List<ItemStack> result = new List<ItemStack>();
        if(visualSlot == null) return result;

        foreach (int i in indices)
        {
            if(i < 0 || i >= visualSlot.Length) continue;
            if (visualSlot[i] == null) continue;

            ItemStack item = visualSlot[i];
            item.transform.SetParent(null);
            visualSlot[i] = null;
            result.Add(item);
        }
        return result;
    }

    public List<ItemStack> DetachItemVisual(ItemData requiredItemData, int amount)
    {
        List<ItemStack> result = new List<ItemStack>();

        if(visualSlot == null) return result;
        // Duyệt ngược từ cuối mảng visualSlot về đầu để ưu tiên
        // bốc các item xếp sau cùng ra trước
        for (int i = visualSlot.Length - 1; i >= 0 && result.Count < amount; i--)
        {
            if (visualSlot[i] != null && visualSlot[i].ItemData == requiredItemData)
            {
                ItemStack item = visualSlot[i];

                item.transform.SetParent(null);
                visualSlot[i] = null; // Xóa khỏi slot

                result.Add(item);
            }
        }
        return result;
    }
}
