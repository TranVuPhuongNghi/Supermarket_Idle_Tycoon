using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float layerDuration = 0.2f; // Thời gian để chuyển đổi layer khi cầm item
    private readonly int moveSpeedHarsh = Animator.StringToHash("Speed");

    private int holdingLayerIndex; // Lớp animation khi đang cầm item

    private Animator Animator => animator;

    private void Awake()
    {
        holdingLayerIndex = animator.GetLayerIndex("Holding Layer");
    }

    public void SetMoveSpeed(float speed)
    {
        animator.SetFloat(moveSpeedHarsh, speed);
    }

    public void SetHold(bool isHolding)
    {
        float result = isHolding ? 1f : 0f;
        StopAllCoroutines();
        StartCoroutine(SmoothLayer(result));
    }

    private IEnumerator SmoothLayer(float result)
    {
        float currentWeight = animator.GetLayerWeight(holdingLayerIndex);
        float elapsedTime = 0f;

        while (elapsedTime < layerDuration)
        {
            elapsedTime += Time.time;
            float t = elapsedTime / layerDuration;
            // Tạo biến value để lưu giá trị layer weight hiện tại theo thời gian elapsedTime
            // Sử dụng Mathf.Lerp để tính toán giá trị layer weight hiện tại dựa trên currentWeight,
            // result và t
            float value = Mathf.Lerp(currentWeight, result, t);
            // Set layer weight của lớp số holdingLayerIndex theo giá trị value
            animator.SetLayerWeight(holdingLayerIndex, value);
            yield return null;
        }
        // Đảm bảo rằng sau khi kết thúc quá trình chuyển đổi,
        // layer weight được đặt chính xác về giá trị result
        animator.SetLayerWeight(holdingLayerIndex, result); 
    }
}
