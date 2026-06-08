using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemFlySpawner : MonoBehaviour
{
    //[Header("Spawn Settings")]
    //[SerializeField] private Transform spawnPoint; // Điểm xuất phát của item bay
    //[SerializeField] private float flyParabolHeight = 1.5f; // Chiều cao bay của item  
    //[SerializeField] private float flyDuration = 0.6f; // Thời gian bay của item

    //public IEnumerator SpawnFlyingItem(GameObject itemPrefab, Vector3 targetPos)
    //{
    //    if(itemPrefab == null) yield break;

    //    GameObject item = Instantiate(itemPrefab, spawnPoint.position, Quaternion.identity);

    //    Vector3 startPos = spawnPoint.position;
    //    float elapsed = 0f; // Thời gian đã trôi qua

    //    while (elapsed < flyDuration)
    //    {
    //        elapsed += Time.deltaTime;

    //        float t = elapsed / flyDuration; // Tỷ lệ thời gian đã trôi qua

    //        // Tại sao lại không dùng t rate quãng đường mà dùng t rate thời gian trong khi
    //        // đây là đang tính một vật thể bay từ vị trí này sang vị trí khác?
    //        // Vì quãng đường có thể khác nhau, nhưng thời gian thì luôn cố định (flyDuration)
    //        // Nên ta dùng t rate thời gian để đảm bảo vật thể luôn bay trong khoảng thời gian cố định
    //        // Dùng t rate quãng đường sẽ làm vật thể bay nhanh chậm không đều tùy vào khoảng cách
    //        // Điều này không mong muốn trong hiệu ứng bay
    //        Vector3 currentPos = ParabolCalculator.Calculate(startPos, targetPos, flyParabolHeight, t);

    //        // Cập nhật vị trí item theo parabol tính toán
    //        // Tại sao không dùng Lerp để di chuyển item?
    //        // Vì Lerp tạo đường thẳng giữa hai điểm, không tạo hiệu ứng bay cong như parabol

    //        item.transform.position = currentPos;
    //        // Quay item liên tục trong khi bay
    //        // Tại sao không dùng Quaternion.Euler để quay?
    //        // Vì Quaternion.Euler sẽ đặt góc quay tuyệt đối, làm item quay không mượt
    //        // Dùng transform.Rotate sẽ quay tương đối theo thời gian, tạo hiệu ứng quay mượt hơn
    //        // Quay quanh trục Y với tốc độ 720 độ/giây
    //        // 720 độ/giây = 360 độ * 2
    //        // Điều này tạo hiệu ứng quay nhanh và rõ ràng khi item bay
    //        item.transform.Rotate(Vector3.up, 360 * Time.deltaTime * 2);

    //        yield return null; // Chờ đến frame tiếp theo
    //    }

    //    Destroy(item); // Hủy item sau khi bay xong
    //}

    //private void OnDrawGizmos()
    //{
    //    if(spawnPoint != null)
    //    {
    //        Gizmos.color = Color.cyan;
    //        Gizmos.DrawSphere(spawnPoint.position, 0.3f);
    //    }
    //}
}
