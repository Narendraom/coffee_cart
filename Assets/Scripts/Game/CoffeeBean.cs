// CoffeeBean.cs
using UnityEngine;

public class CoffeeBean : MonoBehaviour, IInteractable
{
    [Header("Bean Settings")]
    public GameObject beanPrefab;
    public float respawnTime = 2f;

    private bool isAvailable = true;



    public void Interact(PlayerController player)
    {
        if (!CanInteract(player)) return;

        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        if (inventory.AddBean(beanPrefab))
        {
            StartCoroutine(RespawnBean());
        }
    }

    public string GetInteractionText()
    {
        return isAvailable ? "Collect Bean" : "Respawning...";
    }

    public bool CanInteract(PlayerController player)
    {
        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        return isAvailable && inventory.CanCarryMoreBeans;
    }

    System.Collections.IEnumerator RespawnBean()
    {
        isAvailable = false;
        GetComponent<Renderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        yield return new WaitForSeconds(respawnTime);

        isAvailable = true;
        GetComponent<Renderer>().enabled = true;
        GetComponent<Collider>().enabled = true;
    }
}