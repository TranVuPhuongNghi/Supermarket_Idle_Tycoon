using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
/*
 WarehouseStaff (Nhân viên)

Di chuyển theo route: SpawnPoint → A → B → A → SpawnPoint
Method StartWorking(): Nhận danh sách kệ cần fill
Coroutine WorkRoutine(): Xử lý toàn bộ flow di chuyển
Method CheckAndFillNearbyShelves(): Kiểm tra kệ gần đó mỗi frame
Coroutine SpawnItemToShelf(): Spawn item bay parabol
 */
public class WarehouseStaff : MonoBehaviour
{
    [Header("Path")]
    [SerializeField] private Transform[] pathPoints; // Các điểm trên đường đi của nhân viên kho

    [Header("Move Settings")]
    [SerializeField] private float moveSpeed = 5f; // Tốc độ di chuyển của nhân viên kho

    //[Header("Fill Settings")]
    //[SerializeField] private float detectionRadius = 1f; // Bán kính phát hiện kệ để fill
    //[SerializeField] private int itemsPerFill = 5; // Số lượng item fill mỗi giây
    //[SerializeField] private float fillCooldown = 0.2f; // Thời gian để fill một kệ

    //[Header("ItemStack Spawn Settings")]
    //[SerializeField] private float parabolHeight = 2f; // Chiều cao của đường parabol khi di chuyển item
    //[SerializeField] private float itemFlyDuration = 0.5f; // Thời gian bay của item
    //// Điểm spawn item từ nhân viên kho
    //// (ItemStack bay đến WarehouseShelf từ xe đẩy hàng của 1 WarehouseShelfStaff)
    //[SerializeField] private Transform itemSpawnPoint; 

    private bool isWorking = false; // Trạng thái làm việc của nhân viên kho
    private bool isMoving = false; // Trạng thái di chuyển của nhân viên kho    
    //private List<WarehouseShelf> targetWarehouseShelvesList = new List<WarehouseShelf>(); // Danh sách tất cả nhân viên kho

    public bool IsWorking => isWorking; // Property để truy cập trạng thái làm việc
    public bool IsMoving => isMoving;

    [SerializeField] private Animator animator; // Animator của nhân viên kho

    private void Start()
    {
        //gameObject.SetActive(false); // Ẩn nhân viên kho ban đầu
        animator = GetComponent<Animator>();
    }

    public IEnumerator MoveAlongPath()
    {
        if (pathPoints == null || pathPoints.Length < 2)
        {
            Debug.LogError("WarehouseStaff thiếu pathPoints!");
            yield break;
        }

        isMoving = true;

        if (animator != null)
        {
            animator.SetBool("isWalking", true); // Bật animation đi bộ
        }

        // Đi từ đầu đến cuối
        for (int i = 0; i < pathPoints.Length; i++)
        {
            yield return MoveTo(transform.position, pathPoints[i].position);
        }

        // Đi từ cuối về đầu
        // Tại sao phải là i < pathPoints.Length - 1; i--?
        // Vì khi đi ngược từ cuối về đầu 
        // Chúng ta không cần di chuyển đến điểm cuối cùng nữa
        // Vì điểm cuối đã được đến trong lần đi từ đầu đến cuối
        // Do đó, ta chỉ cần di chuyển đến điểm kế tiếp trước đó
        // Giúp tránh việc di chuyển thừa không cần thiết
        for (int i = pathPoints.Length - 2; i >= 0; i--)
        {
            Debug.Log("Staff bắt đầu di chuyển");

            yield return MoveTo(transform.position, pathPoints[i].position);
        }

        if (animator != null)
        {
            animator.SetBool("isWalking", false); // Tắt animation đi bộ
        }

        isMoving = false;
    }

    private IEnumerator MoveTo(Vector3 startPos, Vector3 endPos)
    {
        float distance = Vector3.Distance(startPos, endPos);
        float traveled = 0; // Khoảng cách đã di chuyển 

        while (traveled < distance)
        {
            // Tính toán vị trí hiện tại dựa trên khoảng cách đã di chuyển
            // Vị trí đã di chuyển sẽ được update theo thời gian + tốc độ di chuyển để dịch chuyển vị trí 
            traveled += moveSpeed * Time.deltaTime; // Cập nhật khoảng cách đã di chuyển

            // Tại sao phải tính tỷ lệ hoàn thành di chuyển?
            // Vì tỷ lệ này giúp xác định vị trí hiện tại
            // của nhân viên kho trên đường đi từ startPos đến endPos
            // Tỷ lệ này sẽ được sử dụng để nội suy vị trí giữa hai điểm
            // Giúp nhân viên kho di chuyển mượt mà và chính xác hơn
            // Nội suy là quá trình tính toán vị trí trung gian giữa hai điểm 
            float completedTravelRate = traveled / distance; // Tỷ lệ hoàn thành di chuyển từ 0 đến 1

            // Cập nhật vị trí nhân viên kho
            // Sử dụng Lerp để nội suy vị trí giữa startPos và endPos dựa trên tỷ lệ hoàn thành di chuyển
            // Lerp giữa 2 vector3 là điểm bắt đầu và điểm kết thúc, với tham số thứ 3 là vị trí trung gian
            // Tương tự như Blend giữa 2 điểm theo tỷ lệ completedTravelRate, giúp di chuyển mượt mà
            transform.position = Vector3.Lerp(startPos, endPos, completedTravelRate);

            // Hướng di chuyển từ startPos đến endPos
            // Được chuẩn hóa để chỉ lấy hướng mà không quan tâm đến độ dài
            // Chuẩn hóa là quá trình biến một vector thành một vector đơn vị (độ dài bằng 1)
            // Vector hướng được tính bằng cách lấy hiệu của hai vector và chuẩn hóa nó
            // Tại sao phải lấy hiệu của hai vector? Lấy hiệu của 2 vector nào?
            // Lấy hiệu của endPos và startPos để có được vector hướng từ startPos đến endPos
            Vector3 direction = (endPos - startPos).normalized;

            if (direction != Vector3.zero) // Kiểm tra nếu có hướng di chuyển
            {
                // Quay nhân viên kho theo hướng di chuyển
                // Rotation của nhân viên phải hướng về phía hướng di chuyển mà nhân viên đang đi 
                transform.rotation = Quaternion.LookRotation(direction); 
            }

            //CheckAndFillNearByShelves(); // Kiểm tra và fill các kệ gần đó nếu cần
            yield return null; // Chờ đến frame tiếp theo
        }

        // Tại sao phải đặt vị trí cuối cùng chính xác? 
        // Vì trong quá trình di chuyển, do tính toán nội suy và tốc độ di chuyển
        // có thể dẫn đến việc vị trí cuối cùng không chính xác hoàn toàn
        // Việc đặt vị trí cuối cùng chính xác giúp đảm bảo nhân viên kho đến đúng điểm đích
        // Tránh các lỗi nhỏ về vị trí có thể xảy ra trong quá trình di chuyển
        transform.position = endPos; // Đảm bảo vị trí cuối cùng chính xác
    }

    private void OnDrawGizmos()
    {
        if (pathPoints == null || pathPoints.Length == 0) { return; }

        Gizmos.color = Color.cyan;

        for(int i = 0; i < pathPoints.Length - 1; i++)
        {
            // Nếu như điểm hiện tại và điểm kế tiếp không null
            if (pathPoints[i] != null && pathPoints[i + 1] != null)
            {
                // Vẽ đường nối giữa hai điểm đó trên đường đi
                Gizmos.DrawLine(pathPoints[i].position, pathPoints[i + 1].position);
            }
        }

        Gizmos.color = Color.yellow;
        foreach(var point in pathPoints)
        {
            // Vẽ hình cầu tại mỗi điểm trên đường đi
            // Nếu điểm đó tồn tại, không null thì vẽ hình cầu tại vị trí của điểm đó
            if (point != null)
            {
                // Vẽ hình cầu với bán kính 0.3f tại vị trí của điểm trên đường đi
                Gizmos.DrawSphere(point.position, 0.3f);
            }
        }
    }
}
