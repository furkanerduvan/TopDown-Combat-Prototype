using UnityEngine;
using UnityEngine.SceneManagement;

namespace TopDownCombat
{
    /// <summary>Restarts the scene when the player dies.</summary>
    public class PlayerHealth : Health
    {
        [Header("Death")]
        [SerializeField] private float restartDelay = 0.5f;

        protected override void Die() => Invoke(nameof(RestartScene), restartDelay);

        private void RestartScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
