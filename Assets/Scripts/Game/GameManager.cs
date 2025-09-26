// GameManager.cs
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    public GameObject customerPrefab;
    public Transform servingCounter;
    public float customerSpawnDelay = 2f;

    private int currentMoney = 0;
    private bool gameStarted = false;

    public int Money => currentMoney;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        StartGame();
    }

    void StartGame()
    {
        gameStarted = true;
        SpawnNewCustomer();
        UIManager.Instance.UpdateMoneyDisplay(currentMoney);
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UIManager.Instance.UpdateMoneyDisplay(currentMoney);
    }

    public void SpawnNewCustomer()
    {
        if (!gameStarted) return;

        Invoke(nameof(CreateCustomer), customerSpawnDelay);
    }

    void CreateCustomer()
    {
        if (servingCounter.childCount == 0) // Only spawn if no customer exists
        {
            GameObject newCustomer = Instantiate(customerPrefab, servingCounter.position, servingCounter.rotation);
            newCustomer.transform.SetParent(servingCounter);
        }
    }
}