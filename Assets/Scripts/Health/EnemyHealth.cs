using UnityEngine;

namespace TopDownCombat
{
    /// <summary>Removes the enemy from the scene when it dies.</summary>
    public class EnemyHealth : Health
    {
        [Header("Death")]
        [SerializeField] private float destroyDelay = 0.1f;

        protected override void Die() => Destroy(gameObject, destroyDelay);
    }
}
