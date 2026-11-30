using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UILifeBar : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private AbstractDamageable damageable;

     [SerializeField] private Image lifeBar;


    private void OnEnable()
    {
        if (damageable == null) return;

        damageable.OnDeath += OnDamageableDeath;
        damageable.OnHealthChanged += OnHealthChanged;
    }

    private void OnDisable()
    {
        
    }

    private void OnHealthChanged(int health)
    {
        healthText.text = "" + health;
        lifeBar.rectTransform.localScale = new Vector3(
            (health / 100f),
            lifeBar.rectTransform.localScale.y,
            lifeBar.rectTransform.localScale.z);
    }

    private void OnDamageableDeath()
    {
        healthText.text = "DEAD";
        lifeBar.rectTransform.localScale = new Vector3(0f, lifeBar.rectTransform.localScale.y, lifeBar.rectTransform.localScale.z);
    }
}
