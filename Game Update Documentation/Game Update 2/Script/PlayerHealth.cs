using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public TMP_Text healthText;
    public ShieldHealth shieldHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthText.text = "Health: " + health;
    }

    // Update is called once per frame
    void Update()
    {
        healthText.text = "Health: " + health;
        if (health > 100)
            health = 100;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            ShieldHealth shieldhealth = other.GetComponent<ShieldHealth>();
            if (shieldHealth.durability > 0)
                return;

            health -= 10;
        }
    }
}


