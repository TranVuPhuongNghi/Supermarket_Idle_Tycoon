using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TruckStaff : MonoBehaviour
{
    [Header("Positions")]
    [SerializeField] private Transform parkingPosition;
    [SerializeField] private Transform doorPosition;

    [Header("Movements")]
    [SerializeField] private float moveSpeed = 2f;
    // Start is called before the first frame update
    void Start()
    {
        // Cho xe đậu ở vị trí ban đầu khi bắt đầu
        if (parkingPosition != null)
        {
            transform.position = parkingPosition.position;
        }
    }
    // Di chuyển đến cửa
    public IEnumerator MoveToDoor()
    {
        yield return MoveToPosition(doorPosition.position);
    }
    // Di chuyển đến vị trí đậu xe ban đầu 
    public IEnumerator MoveToParking()
    {
        yield return MoveToPosition(parkingPosition.position);
    }

    public IEnumerator MoveToPosition(Vector3 target)
    {
        Vector3 start = transform.position; // Vị trí bắt đầu
        // Khoảng cách từ vị trí bắt đầu đến vị trí mục tiêu
        float distance = Vector3.Distance(start, target); 
        float traveled = 0f; // Khoảng cách đã đi được

        while (traveled < distance) // Nếu chưa đi hết khoảng cách
        {
            traveled += moveSpeed * Time.deltaTime; // Cập nhật khoảng cách đã đi được
            float rate = traveled / distance; // Tỉ lệ đã đi được
            transform.position = Vector3.Lerp(start, target, rate); // Di chuyển theo tỉ lệ
            yield return null; // Chờ đến frame tiếp theo
        }
        transform.position = target; // Đảm bảo vị trí cuối cùng chính xác
    }

    private void OnDrawGizmos()
    {
        if (parkingPosition != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(parkingPosition.position, 0.2f);
            Gizmos.DrawLine(transform.position, parkingPosition.position);
        }
        if (doorPosition != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(doorPosition.position, 0.2f);
            Gizmos.DrawLine(transform.position, doorPosition.position);
        }
    }
}
