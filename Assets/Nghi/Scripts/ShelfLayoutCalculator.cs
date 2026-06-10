using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShelfLayoutCalculator : MonoBehaviour
{
    public static Vector3 CalculateItemPosition(
    int index,
    int itemPerRow,
    float spacingX,
    float spacingY)
    {
        int rowIndex = index / itemPerRow;
        int indexInRow = index % itemPerRow;

        float totalWidth = (itemPerRow - 1) * spacingX;
        float startX = -totalWidth * 0.5f;
        float x = startX + indexInRow * spacingX;

        float y = rowIndex * spacingY;

        return new Vector3(x, y, 0f);
    }
}
