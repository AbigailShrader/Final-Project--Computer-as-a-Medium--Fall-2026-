using UnityEngine;

public class ShieldPack : MonoBehaviour

{
    public ShieldHealth shieldHealth;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ShieldHealth shieldHealth = other.GetComponent<ShieldHealth>();
            shieldHealth.durability += 1;
            Destroy(gameObject);
        }
    }
}
