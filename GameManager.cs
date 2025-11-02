using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int currency = 0;
    public Transform respawnPoint;

    public int score = 0;
    public int highScore;

    GameObject player;
    GameObject shop;
    GameObject enemies;
    GameObject safezone;
    GameObject weapon;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        shop = GameObject.FindWithTag("Shop");
        enemies = GameObject.FindWithTag("enemies");
        safezone = GameObject.FindWithTag("safe");
        weapon = GameObject.FindWithTag("Weapon");
        HudManager.Instance?.UpdateCurrency(currency);
    }

    public void EndGame()
    {
        foreach(Transform child in enemies.transform)
        {
            child.GetComponent<EnemyAI>().enabled = false;
        }

        player.GetComponent<CharacterController>().enabled = false;
        player.transform.position = respawnPoint.position;
        player.transform.rotation = respawnPoint.rotation;
        player.GetComponent<CharacterController>().enabled = true;

        safezone.GetComponent<SafeZone>().gameStarted = false;

        player.GetComponent<PlayerHealth>().ResetHealth();
        weapon.GetComponent<Weapon>().RefillAmmo();
        shop.GetComponent<ShopManager>().OpenShop();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            shop.GetComponent<ShopManager>().CloseShop();
        }
    }

    public void AddCurrency(int amount)
    {
        currency += amount;
        score += amount;
        HudManager.Instance?.UpdateCurrency(currency);
    }

    public bool SpendCurrency(int amount)
    {
        if (currency >= amount)
        {
            currency -= amount;
            HudManager.Instance?.UpdateCurrency(currency);
            return true;
        }
        return false;
    }

    public void PlayerDied()
    {
        highScore = score;
        score = 0;
        Debug.Log("Player Died!");
        EndGame();
    }
}