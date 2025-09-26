// CoinAnimation.cs
using UnityEngine;

public class CoinAnimation : MonoBehaviour
{
    public float animationDuration = 1f;
    public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    public void AnimateToTarget(Transform target)
    {
        StartCoroutine(AnimateToPosition(target.position));
    }

    System.Collections.IEnumerator AnimateToPosition(Vector3 targetPosition)
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / animationDuration;
            float curveProgress = moveCurve.Evaluate(progress);

            transform.position = Vector3.Lerp(startPosition, targetPosition, curveProgress);

            yield return null;
        }

        Destroy(gameObject);
    }
}