using UnityEngine;

namespace TopDownCombat
{
    /// <summary>A character that chases and shoots the player while it can see them.</summary>
    public class Enemy : Character
    {
        [Header("Distances")]
        [SerializeField] private float visionRadius = 8f;
        [SerializeField] private float shootDistance = 6f;
        [SerializeField] private float stopDistance = 1.5f;

        [Header("Layers")]
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private LayerMask wallLayer;

        protected override string TargetTag => "Player";

        private void FixedUpdate()
        {
            Transform player = FindVisiblePlayer();
            if (player == null) return;

            Vector2 toPlayer = (Vector2)player.position - Position;
            float distance = toPlayer.magnitude;

            LookAt(player.position);
            if (distance > stopDistance) Move(toPlayer.normalized);
            if (distance <= shootDistance) TryShoot();
        }

        /// <summary>Returns the player, or null if they are too far away or behind a wall.</summary>
        private Transform FindVisiblePlayer()
        {
            Collider2D player = Physics2D.OverlapCircle(Position, visionRadius, playerLayer);
            if (player == null) return null;

            bool isBehindWall = Physics2D.Linecast(Position, player.transform.position, wallLayer);
            return isBehindWall ? null : player.transform;
        }
    }
}
