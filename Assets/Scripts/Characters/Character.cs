using UnityEngine;

namespace TopDownCombat
{
    /// <summary>Base class for anything that can move, aim and shoot.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
    public abstract class Character : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 3f;

        [Header("Shooting")]
        [SerializeField] private Transform firePoint;
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private float shootCooldown = 1f;

        private Rigidbody2D body;
        private SpriteRenderer sprite;
        private float nextShotTime;

        /// <summary>Tag of the objects this character's projectiles can hurt.</summary>
        protected abstract string TargetTag { get; }

        protected Vector2 Position => body.position;

        protected virtual void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            sprite = GetComponent<SpriteRenderer>();
        }

        /// <summary>Moves one physics step. Call it from FixedUpdate.</summary>
        protected void Move(Vector2 direction)
        {
            body.MovePosition(body.position + direction * (moveSpeed * Time.fixedDeltaTime));
        }

        protected void LookAt(Vector2 point)
        {
            Vector2 direction = point - Position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            sprite.flipY = direction.x < 0f; // Keeps the sprite from turning upside down.
        }

        /// <summary>Shoots if the cooldown is over.</summary>
        protected void TryShoot()
        {
            if (Time.time < nextShotTime) return;

            nextShotTime = Time.time + shootCooldown;
            Projectile projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            projectile.SetTarget(TargetTag);
        }
    }
}
