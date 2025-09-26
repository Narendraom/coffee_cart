// Customer.cs
using UnityEngine;

public class Customer : MonoBehaviour, IInteractable
{
    [Header("Customer Settings")]
    public int rewardAmount = 10;
    public float waitTime = 30f;
    public Transform coinTargetUI;

    private bool isWaiting = true;
    private float currentWaitTime = 0f;

    void Update()
    {
        if (isWaiting)
        {
            currentWaitTime += Time.deltaTime;
            if (currentWaitTime >= waitTime)
            {
                // Customer leaves without buying
                GameManager.Instance.SpawnNewCustomer();
                Destroy(gameObject);
            }
        }
    }

    public void Interact(PlayerController player)
    {
        if (!CanInteract(player)) return;

        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        if (inventory.RemoveCoffee())
        {
            ServeCoffee();
        }
    }

    public string GetInteractionText()
    {
        return "Serve Coffee";
    }

    public bool CanInteract(PlayerController player)
    {
        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        return isWaiting && inventory.HasCoffee;
    }

    void ServeCoffee()
    {
        isWaiting = false;

        // Reward player
        GameManager.Instance.AddMoney(rewardAmount);

        // Animate coins
        UIManager.Instance.AnimateCoins(transform.position, rewardAmount);

        // Spawn new customer
        GameManager.Instance.SpawnNewCustomer();

        // Remove this customer
        Destroy(gameObject);
    }
}