using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShelfDetector : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private LayerMask targetLayerMask;

    public List<IShelf_Refill> DetectWarehouseShelves(IActor actor)
    {
        // Khởi tạo danh sách để lưu các kệ được phát hiện
        List<IShelf_Refill> detectedWarehouseShelves = new List<IShelf_Refill>();

        // Sử dụng OverlapSphere để phát hiện các collider trong bán kính
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRadius, targetLayerMask);

        // Duyệt qua các collider và kiểm tra xem có phải là WarehouseShelf không
        foreach (Collider col in colliders)
        {
            IShelf_Refill shelf = col.GetComponent<IShelf_Refill>();

            if (shelf == null || shelf.IsFull) continue;

            if (shelf.CanActorRefill(actor))
            {
                // Thêm kệ vào danh sách các kệ được phát hiện
                detectedWarehouseShelves.Add(shelf);
            }
        }
        // Trả về danh sách các kệ được phát hiện
        return detectedWarehouseShelves;
    }

    private void OnDrawGizmos()
    {
        // Vẽ hình cầu để hiển thị bán kính phát hiện trong Scene view
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
