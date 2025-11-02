using UnityEngine;

public enum PowerupType { Health, Ammo}
public class PowerupPickup : MonoBehaviour
{
    public PowerupType type;
    public float duration = 10f; 
    public int amount = 25;
    GameObject weapon;

    void Start()
    {
        weapon = GameObject.FindWithTag("Weapon");
    }

    public void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponent<PlayerHealth>();
        var ammo = weapon.GetComponent<Weapon>();

        if (type == PowerupType.Health)
        {
            player.Heal(amount);
        }
        else if(type == PowerupType.Ammo)
        {
            ammo.AddAmmo(amount);
        }
        Destroy(gameObject);
    }
}