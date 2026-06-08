using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ParabolCalculator
{
    // Tính toán vị trí trên đường parabol giữa hai điểm start và end
    // height: độ cao tối đa của parabol
    // t: tham số từ 0 đến 1 xác định vị trí dọc theo parabol
    // Trả về vị trí Vector3 trên parabol tại tham số t
    // Công thức yOffset = height * 4f * t * (1f - t) tạo ra độ cao parabol
    // với đỉnh tại t = 0.5
    // Khi t = 0 hoặc t = 1, yOffset = 0 (tại điểm bắt đầu và kết thúc)
    // Khi t = 0.5, yOffset = height (điểm cao nhất của parabol)
    // Điều này tạo ra một đường parabol mượt mà giữa hai điểm

    public static Vector3 Calculate(
        Vector3 start,
        Vector3 end,
        float height,
        float t)
    {
        //// Vị trí trung gian giữa start và end
        //Vector3 mid = Vector3.Lerp(start, end, t); 
        //float yOffset = height * 4f * t * (1f - t);
        //mid.y += yOffset;
        //return mid;

        // Horizontal move (linear, constant time)
        Vector3 horizontal = Vector3.Lerp(
            new Vector3(start.x, 0f, start.z),
            new Vector3(end.x, 0f, end.z),
            t
        );

        // Vertical parabol (pure visual)
        // 4 * t * (1 - t) : Đây là công thức toán học của một đường Parabol.
        // Khi t = 0.5: 4 * 0.5 * (1 - 0.5) = 4 * 0.25 = 1. Nhân với height là ra đúng đỉnh Parabol.
        float y = Mathf.Lerp(start.y, end.y, t)
                  + height * 4f * t * (1f - t);

        return new Vector3(horizontal.x, y, horizontal.z);
    }
}
