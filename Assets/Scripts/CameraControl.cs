using UnityEngine;
using System.Collections;

public class CameraControl : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;

    private Vector3 shakeOffset;
    private Coroutine shakeRoutine;
    private Coroutine hitPauseRoutine;
    private float hitPauseEnd;

    void LateUpdate()
    {
        if (!target) return;

        transform.position = target.position + offset + shakeOffset;
    }

    public void Shake(float duration = 0.1f, float strength = 0.15f)
    {
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(DoShake(duration, strength));
    }

    public void HitPause(float duration)
    {
        // A second hit extends the running pause instead of starting another one.
        hitPauseEnd = Mathf.Max(hitPauseEnd, Time.realtimeSinceStartup + duration);
        if (hitPauseRoutine == null) hitPauseRoutine = StartCoroutine(HitStop());
    }

    IEnumerator DoShake(float duration, float strength)
    {
        float t = 0f;

        while (t < duration)
        {
            shakeOffset = (Vector3)Random.insideUnitCircle * strength;
            t += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
    }

    IEnumerator HitStop()
    {
        Time.timeScale = 0f;
        while (Time.realtimeSinceStartup < hitPauseEnd) yield return null;
        Time.timeScale = 1f;
        hitPauseRoutine = null;
    }
}
