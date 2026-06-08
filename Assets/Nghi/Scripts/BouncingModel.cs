using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncingModel : MonoBehaviour
{
    [Header("Bounce Settings")]
    [SerializeField] private float bounceScale = 1.5f;
    [SerializeField] private float bounceDuration = 0.2f;

    private Vector3 originalScale;
    private Coroutine bounceCoroutine;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void HandleBounce()
    {
        if (bounceCoroutine != null)
        {
            StopCoroutine(bounceCoroutine);
        }

        bounceCoroutine = StartCoroutine(BounceCoroutine());
    }

    private IEnumerator BounceCoroutine()
    {
        yield return HandleScale(originalScale * bounceScale, bounceDuration * 0.4f);
        yield return HandleScale(originalScale, bounceDuration * 0.5f);
    }

    private IEnumerator HandleScale(Vector3 targetLocalScale, float _time)
    {
        Vector3 startLocalScale = transform.localScale;

        float time = 0f;

        while (time < _time)
        {
            transform.localScale = Vector3.Lerp(startLocalScale, targetLocalScale, time / _time);
            time += Time.deltaTime;
            yield return null;
        }

        transform.localScale = targetLocalScale;
    }
}
