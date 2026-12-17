using TMPro;
using UnityEngine;

namespace TopDownCombat
{
    /// <summary>Shows the player's health. Updates only when it changes.</summary>
    public class PlayerHealthUI : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private TMP_Text healthText;

        private void Start()
        {
            playerHealth.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy() => playerHealth.Changed -= Refresh;

        private void Refresh() => healthText.text = playerHealth.Current.ToString();
    }
}
