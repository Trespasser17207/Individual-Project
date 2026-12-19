using Unity.VisualScripting;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [Header("Health Bar GUI")]
    [SerializeField] RectTransform healthBar;
    private float health, maxHealth;
    private GameObject Player;

    void Start()
    {
        maxHealth = 500f;
        health = maxHealth;
        Player = gameObject;
    }

    public void burn(int damage)
    {
        if (health > 0)
        {
            health -= damage;
            healthBar.sizeDelta = new Vector2 (health, 50);
        }
        else
        {
            //death
        }
    }
}
