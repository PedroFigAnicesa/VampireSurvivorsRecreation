
using UnityEngine;
using TMPro;

public class PlayerHealthHUD : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public TMP_Text hpText;

    void Update()
    {
        if (playerHealth == null || hpText == null)
            return;

        hpText.text = "HP: " + playerHealth.currentHealth;
    }
}
