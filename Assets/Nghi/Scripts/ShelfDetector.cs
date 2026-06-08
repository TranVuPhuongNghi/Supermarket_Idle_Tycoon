using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Script này gắn vào nhân viên kho hoặc đối tượng nào đó
// để phát hiện các kệ hàng trong bán kính nhất định

// Không gắn vào các WarehouseShelf vì mục đích của script này là để phát hiện kệ
// từ một vị trí khác (ví dụ: từ nhân viên kho)
public class ShelfDetector : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private LayerMask targetLayerMask;

    // Một hàm trả về danh sách các WarehouseShelf được phát hiện trong bán kính
    // Lúc nào cũng vậy, muốn tìm kiếm những đối tượng nào đó với một điều kiện nào đó
    // thì sẽ trả về một danh sách các đối tượng đó chứ không phải trả về một đối tượng duy nhất

    // Mà muốn tìm thì tìm xong phải có một List để lưu các đối tượng đã tìm được, do đó 
    // phải tạo một biến List<WarehouseShelf> detectedWarehouseShelves để lưu các kệ được phát hiện
    public List<IShelf_Refill> DetectWarehouseShelves()
    {
        // Khởi tạo danh sách để lưu các kệ được phát hiện
        List<IShelf_Refill> detectedWarehouseShelves = new List<IShelf_Refill>();

        // Sử dụng OverlapSphere để phát hiện các collider trong bán kính
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRadius, targetLayerMask);

        // Duyệt qua các collider và kiểm tra xem có phải là WarehouseShelf không
        foreach (Collider col in colliders)
        {
            // Lấy component WarehouseShelf từ collider
            // Nếu collider đó đúng là WarehouseShelf thì lưu nó vào biến WarehouseShelf shelf
            IShelf_Refill shelf = col.GetComponent<IShelf_Refill>();
            // Nếu như shelf khác null, tức là collider đó đúng là WarehouseShelf
            // Nếu nó là kệ và nó đang "đói" (cần refill) thì hốt nó vào list
            if (shelf != null && !shelf.IsFull)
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
