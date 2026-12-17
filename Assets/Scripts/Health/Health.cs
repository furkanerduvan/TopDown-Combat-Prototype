using System;
using System.Collections;
using UnityEngine;

namespace TopDownCombat
{
    /// <summary>Base class for anything that can be hurt. Subclasses decide what happens on death.</summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(AudioSource))]
    public abstract class Health : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 3;

        [Header("Hit feedback")]
        [SerializeField] private Color hitColor = Color.red;
        [SerializeField] private float flashDuration = 0.1f;
        [SerializeField] private AudioClip hitSfx;

        private SpriteRenderer sprite;
        private AudioSource audioSource;
        private CameraControl cameraControl;
        private Color originalColor;

        public event Action Changed;

        public int Current { get; private set; }

        private bool IsDead => Current <= 0;

        private void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            audioSource = GetComponent<AudioSource>();
            cameraControl = FindObjectOfType<CameraControl>();

            originalColor = sprite.color;
            Current = maxHealth;
        }

        public void TakeDamage(int damage)
        {
            if (IsDead) return;

            Current = Mathf.Max(Current - damage, 0);
            Changed?.Invoke();
            PlayHitFeedback();

            if (IsDead) Die();
        }

        protected abstract void Die();

        private void PlayHitFeedback()
        {
            if (hitSfx != null) audioSource.PlayOneShot(hitSfx);
            if (cameraControl != null) cameraControl.PlayHitEffect();

            StopAllCoroutines(); // Restarts the flash if one is already running.
            StartCoroutine(Flash());
        }

        private IEnumerator Flash()
        {
            sprite.color = hitColor;
            yield return new WaitForSeconds(flashDuration);
            sprite.color = originalColor;
        }
    }
}
