using UnityEngine;

namespace TopDownCombat
{
    /// <summary>Flies forward and hurts the first target it touches.</summary>
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 20f;
        [SerializeField] private int damage = 1;
        [SerializeField] private float lifeTime = 2f;

        private string targetTag;

        /// <summary>Only objects with this tag are hurt.</summary>
        public void SetTarget(string tagToHurt) => targetTag = tagToHurt;

        private void Start() => Destroy(gameObject, lifeTime);

        private void Update() => transform.Translate(Vector2.right * (speed * Time.deltaTime));

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(targetTag))
            {
                if (other.TryGetComponent(out Health health)) health.TakeDamage(damage);
                Destroy(gameObject);
            }
            else if (other.CompareTag("Wall"))
            {
                Destroy(gameObject);
            }
        }
    }
}
