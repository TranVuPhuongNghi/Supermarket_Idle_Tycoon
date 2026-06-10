using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ParabolCalculator
{
    public static Vector3 Calculate(
        Vector3 start,
        Vector3 end,
        float height,
        float t)
    {
        Vector3 horizontal = Vector3.Lerp(
            new Vector3(start.x, 0f, start.z),
            new Vector3(end.x, 0f, end.z),
            t
        );

        float y = Mathf.Lerp(start.y, end.y, t)
                  + height * 4f * t * (1f - t);

        return new Vector3(horizontal.x, y, horizontal.z);
    }
}
