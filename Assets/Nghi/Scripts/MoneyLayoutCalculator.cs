using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class MoneyLayoutCalculator
{
    public static Vector3 GetPosition(
        int index,
        int maxPerLayer,
        int rows,
        int cols,
        float spacingX,
        float spacingY,
        float spacingZ)
    {
        // 1. Tầng hiện tại
        int layer = index / maxPerLayer;

        // 2. Vị trí trong tầng
        int indexInLayer = index % maxPerLayer;

        // 3. Hàng & cột trong tầng
        int row = indexInLayer / cols;
        int col = indexInLayer % cols;

        //float xPos = col * spacingX - (cols - 1) * spacingX / 2f;
        //float yPos = layer * offsetY;
        //float zPos = row * spacingZ - (rows - 1) * spacingZ / 2f;

        return new Vector3(
            col * spacingX,
            layer * spacingY,
            row * spacingZ
        );
    }

}
