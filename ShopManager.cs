using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public GameObject shopPanel;
    public GameObject player;

    void start()
    {
        player = GameObject.FindWithTag("Player");
    }

    public void OpenShop()
    {
        shopPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.visible = true;   
        Cursor.lockState = CursorLockMode.None;
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        Time.timeScale = 1f;     
        Cursor.visible = false;   
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void BuyHealth()
    {
        int cost = 50;
        if (GameManager.Instance.SpendCurrency(cost))
        {
            player.GetComponent<PlayerHealth>().maxHealth += 5;
            player.GetComponent<PlayerHealth>().currentHealth = player.GetComponent<PlayerHealth>().maxHealth;
        }
    }

    public void BuyDamage()
    {
        int cost = 75;
        if (GameManager.Instance.SpendCurrency(cost))
        {
            player.GetComponentInChildren<Weapon>().damage += 5;
        }
    }

    public void BuySpeed()
    {
        int cost = 60;
        if (GameManager.Instance.SpendCurrency(cost))
        {
            var speed = player.GetComponent<PlayerMovement>();
            speed.walkSpeed += 1f;
            speed.sprintSpeed += 1f;
        }
    }
}
