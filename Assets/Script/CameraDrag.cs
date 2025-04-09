using UnityEngine;

public class CameraDrag : MonoBehaviour
{
    Vector2 touchStartPos;
    Vector2 touchCurrentPos;
    bool isDragging = false;
    float dragSpeed = 0.0001f;

    void Update()
    {
        // Khi bắt đầu chạm (hoặc click chuột)
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            touchStartPos = Input.mousePosition;
        }

        // Khi đang giữ và kéo (hoặc giữ chuột trái)
        if (isDragging && Input.GetMouseButton(0))
        {
            touchCurrentPos = Input.mousePosition;
            Vector2 delta = touchCurrentPos - touchStartPos;

            // Xử lý kéo camera ở đây (dịch chuyển hoặc xoay)
            Debug.Log("Kéo: " + delta);
            transform.position += new Vector3(delta.x * dragSpeed, 0, delta.y * dragSpeed);

        }

        // Khi thả tay ra (hoặc nhả chuột)
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }
}
