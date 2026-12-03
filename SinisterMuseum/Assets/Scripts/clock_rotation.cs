using UnityEngine;
using System.Collections;

public class clock_rotation : MonoBehaviour
{
    [SerializeField] float rotateTime;


    public void GetRotateTime(float time)
    {
        rotateTime = time;
        StartCoroutine(RotateLoop(time));
    }

    private IEnumerator RotateLoop(float time)
    {
        while (true)
        {
            yield return StartCoroutine(RotateOverTime(time));
        }
    }

    private IEnumerator RotateOverTime(float duration)
    {
        float elapsed = 0f;
        Quaternion startRotation = transform.localRotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float rotationAmount = 360f * t;
            transform.localRotation = startRotation * Quaternion.Euler(0f, 0f, -rotationAmount);
            yield return null;
        }

        transform.localRotation = startRotation * Quaternion.Euler(0f, 0f, 360f);
    }
}
