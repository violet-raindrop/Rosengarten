using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
public class Health : MonoBehaviour
{
    // connecting player to healthbar
    public float HP, MaxHP, width, height;
    [SerializeField]
    private RectTransform healthbar;

    // health setters to ensure bar follows proportions

    public void SetMaxHealth(float maxHealth)
    {
        MaxHP = maxHealth;
    }

    public void SetHealth(float health)
    {
        HP = health;
        float newWidth = (HP / MaxHP) * width;

        healthbar.sizeDelta = new Vector2(newWidth, height);
    }
}
