using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterAnimation : MonoBehaviour
{
    [SerializeField] protected Animator animator;
    [SerializeField] private float layerDuration = 0.2f;

    private readonly int moveSpeedHash = Animator.StringToHash("Speed");
    private int holdingLayerIndex;
    private Coroutine coroutine;

    private IHolderAnimatable targetHolderAnimatable;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        holdingLayerIndex = animator.GetLayerIndex("Holding Layer");

        if (holdingLayerIndex == -1)
        {
            Debug.LogWarning($"[Animation] 'Holding Layer' không tìm thấy trên {gameObject.name}!");
        }

        targetHolderAnimatable = GetComponent<IHolderAnimatable>();
        if (targetHolderAnimatable == null)
        {
            targetHolderAnimatable = GetComponentInChildren<IHolderAnimatable>();
        }
    }

    private void OnEnable()
    {
        // Đăng ký lắng nghe sự kiện thay đổi số lượng đồ trên tay
        if (targetHolderAnimatable != null)
        {
            targetHolderAnimatable.OnHoldingStateChanged += HandleHoldingStateChanged;
            // Cập nhật trạng thái ngay khi vừa bật Object lên
            HandleHoldingStateChanged(targetHolderAnimatable.IsHoldingItems);
        }
    }

    private void OnDisable()
    {
        // Hủy đăng ký để tránh memory leak
        if (targetHolderAnimatable != null)
        {
            targetHolderAnimatable.OnHoldingStateChanged -= HandleHoldingStateChanged;
        }
    }

    private void HandleHoldingStateChanged(bool isHolding)
    {
        SetHold(isHolding);
    }

    public virtual void SetMoveSpeed(float speedPercent)
    {
        if (animator == null) return;

        animator.SetFloat(moveSpeedHash, Mathf.Clamp01(speedPercent));
    }

    public virtual void SetHold(bool isHolding)
    {
        if (animator == null || holdingLayerIndex == -1) return;

        float targetWeight = isHolding ? 1f : 0f;

        if (coroutine != null) { StopCoroutine(coroutine); }

        coroutine = StartCoroutine(SmoothLayerRoutine(targetWeight));
    }

    public IEnumerator SmoothLayerRoutine(float targetWeight)
    {
        float currentWeight = animator.GetLayerWeight(holdingLayerIndex);

        float elapsedTime = 0f;

        while (elapsedTime < layerDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / layerDuration;

            float value = Mathf.Lerp(currentWeight, targetWeight, t);
            animator.SetLayerWeight(holdingLayerIndex, value);
            yield return null;
        }

        animator.SetLayerWeight(holdingLayerIndex, targetWeight);
        coroutine = null;
    }
}
