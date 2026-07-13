using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WarehouseStaff : MonoBehaviour, IActor
{
    [Header("Path")]
    [SerializeField] private Transform[] pathPoints; // Các điểm trên đường đi của nhân viên kho

    [Header("Move Settings")]
    [SerializeField] private float moveSpeed = 5f; // Tốc độ di chuyển của nhân viên kho

    private bool isWorking = false; // Trạng thái làm việc của nhân viên kho
    private bool isMoving = false; // Trạng thái di chuyển của nhân viên kho   

    public bool IsWorking => isWorking; // Property để truy cập trạng thái làm việc
    public bool IsMoving => isMoving;

    [Header("References")]
    [SerializeField] private StaffAnimation staffAnimation;

    public ActorType ActorType => ActorType.WarehouseStaff;

    private void Start()
    {
        if (staffAnimation == null) staffAnimation = GetComponent<StaffAnimation>();
    }

    public IEnumerator MoveAlongPath()
    {
        if (pathPoints == null || pathPoints.Length < 2)
        {
            Debug.LogError("WarehouseStaff thiếu pathPoints!");
            yield break;
        }

        isMoving = true;

        // Đi từ đầu đến cuối
        for (int i = 0; i < pathPoints.Length; i++)
        {
            yield return MoveTo(transform.position, pathPoints[i].position);
        }

        for (int i = pathPoints.Length - 2; i >= 0; i--)
        {
            Debug.Log("Staff bắt đầu di chuyển");

            yield return MoveTo(transform.position, pathPoints[i].position);
        }

        if (staffAnimation != null) staffAnimation.SetMoveSpeed(0f);
        isMoving = false;
    }

    private IEnumerator MoveTo(Vector3 startPos, Vector3 endPos)
    {
        float distance = Vector3.Distance(startPos, endPos);
        float traveled = 0; // Khoảng cách đã di chuyển 

        if (staffAnimation != null) staffAnimation.SetMoveSpeed(1f);

        while (traveled < distance)
        {
            traveled += moveSpeed * Time.deltaTime; // Cập nhật khoảng cách đã di chuyển

            // Nội suy là quá trình tính toán vị trí trung gian giữa hai điểm 
            float completedTravelRate = traveled / distance; // Tỷ lệ hoàn thành di chuyển từ 0 đến 1

            transform.position = Vector3.Lerp(startPos, endPos, completedTravelRate);

            Vector3 direction = (endPos - startPos).normalized;

            if (direction != Vector3.zero) // Kiểm tra nếu có hướng di chuyển
            {
                transform.rotation = Quaternion.LookRotation(direction); 
            }

            yield return null; // Chờ đến frame tiếp theo
        }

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
            if (point != null)
            {
                Gizmos.DrawSphere(point.position, 0.3f);
            }
        }
    }
}
