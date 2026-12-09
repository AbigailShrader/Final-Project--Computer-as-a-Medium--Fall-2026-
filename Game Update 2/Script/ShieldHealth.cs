using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class ShieldHealth : MonoBehaviour
{
    public int durability = 0;
    public GameObject ShieldPrefab;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        durability = 0;
    }

    // Update is called once per frame
    void Update()
    {
       if (durability > 1)
           durability = 1;

       if (durability < 0)
           durability = 0;

       if (durability == 0)
        {
            ShieldPrefab.SetActive(false);
        }
       else if (durability == 1)
        {
            ShieldPrefab.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            durability -= 1;
        }
        if (other.CompareTag("Trap"))
        {
            durability -= 1;
        }
        if (other.CompareTag("hiddentrap"))
        {
            durability -= 1;
        }
    }

    




}
