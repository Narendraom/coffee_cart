// CoffeeMachine.cs
using UnityEngine;
using UnityEngine.UI;

public class CoffeeMachine : MonoBehaviour, IInteractable
{
    [Header("Machine Settings")]
    public float processingTime = 3f;
    public GameObject coffeePrefab;
    public Transform coffeeSpawnPoint;
    public Slider progressBar;

    private bool isProcessing = false;
    private bool hasCoffeeReady = false;
    private GameObject spawnedCoffee;
    private float currentProcessTime = 0f;

    void Start()
    {
        if (progressBar != null)
            progressBar.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isProcessing)
        {
            currentProcessTime += Time.deltaTime;
            float progress = currentProcessTime / processingTime;

            if (progressBar != null)
                progressBar.value = progress;

            if (progress >= 1f)
            {
                CompleteProcessing();
            }
        }
    }

    public void Interact(PlayerController player)
    {
        PlayerInventory inventory = player.GetComponent<PlayerInventory>();

        if (hasCoffeeReady && inventory.CanCarryMoreCoffee)
        {
            // Pick up coffee
            inventory.AddCoffee(coffeePrefab);
            Destroy(spawnedCoffee);
            hasCoffeeReady = false;
        }
        else if (!isProcessing && !hasCoffeeReady && inventory.HasBeans)
        {
            // Start processing
            inventory.RemoveBean();
            StartProcessing();
        }
    }

    public string GetInteractionText()
    {
        if (hasCoffeeReady) return "Collect Coffee";
        if (isProcessing) return "Processing...";
        return "Process Bean";
    }

    public bool CanInteract(PlayerController player)
    {
        PlayerInventory inventory = player.GetComponent<PlayerInventory>();

        if (hasCoffeeReady) return inventory.CanCarryMoreCoffee;
        if (isProcessing) return false;
        return inventory.HasBeans;
    }

    void StartProcessing()
    {
        isProcessing = true;
        currentProcessTime = 0f;

        if (progressBar != null)
            progressBar.gameObject.SetActive(true);
    }

    void CompleteProcessing()
    {
        isProcessing = false;
        hasCoffeeReady = true;

        if (progressBar != null)
            progressBar.gameObject.SetActive(false);

        // Spawn coffee cup
        spawnedCoffee = Instantiate(coffeePrefab, coffeeSpawnPoint.position, coffeeSpawnPoint.rotation);
        spawnedCoffee.GetComponent<Collider>().enabled = false; // Prevent physics interference
    }
}