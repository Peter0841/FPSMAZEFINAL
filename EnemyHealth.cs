using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public int reward = 10;

    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    void Start()
    {
        currentHealth = maxHealth;

        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
    }

    private IEnumerator FlashRed()
    {
        Renderer rend = GetComponent<Renderer>();

        Color originalColor = rend.material.color;
        rend.material.color = Color.red;

        yield return new WaitForSeconds(0.1f); 

        rend.material.color = originalColor;
        yield return new WaitForSeconds(0.1f);
    }

    public void TakeDamage(int amount)
    {
        StartCoroutine(FlashRed());
        currentHealth -= amount;
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        GameManager.Instance.AddCurrency(reward);
        Destroy(gameObject);
    }
}