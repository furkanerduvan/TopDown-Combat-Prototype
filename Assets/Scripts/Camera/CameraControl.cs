using System.Collections;
using UnityEngine;

namespace TopDownCombat
{
    /// <summary>Follows the target and plays the shake and short freeze of a hit.</summary>
    public class CameraControl : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset;

        [Header("Hit effect")]
        [SerializeField] private float shakeDuration = 0.12f;
        [SerializeField] private float shakeStrength = 0.2f;
        [SerializeField] private float pauseDuration = 0.05f;

        private Vector3 shakeOffset;

        private void LateUpdate()
        {
            if (target != null) transform.position = target.position + offset + shakeOffset;
        }

        /// <summary>Freezes the game for a moment and shakes the camera. A new hit restarts both.</summary>
        public void PlayHitEffect()
        {
            StopAllCoroutines();
            StartCoroutine(Pause());
            StartCoroutine(Shake());
        }

        private IEnumerator Pause()
        {
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(pauseDuration);
            Time.timeScale = 1f;
        }

        private IEnumerator Shake()
        {
            for (float time = 0f; time < shakeDuration; time += Time.deltaTime)
            {
                shakeOffset = Random.insideUnitCircle * shakeStrength;
                yield return null;
            }

            shakeOffset = Vector3.zero;
        }
    }
}
