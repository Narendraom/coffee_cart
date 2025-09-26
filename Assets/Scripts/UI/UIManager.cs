// UIManager.cs
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Elements")]
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI notifications;
    public GameObject coinPrefab;
    public Transform coinStartPoint;
    public Transform coinTargetPoint;
    public Canvas uiCanvas;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UpdateMoneyDisplay(int money)
    {
        if (moneyText != null)
            moneyText.text = "$" + money.ToString();
    }

    public void UpdateNotification(string text)
    {
        if (notifications != null)
            notifications.text = text;
    }

    public void AnimateCoins(Vector3 worldPosition, int amount)
    {
        if (coinPrefab == null || uiCanvas == null) return;

        Vector3 screenPosition = Camera.main.WorldToScreenPoint(worldPosition);

        for (int i = 0; i < amount / 5; i++) // Create fewer coins for performance
        {
            GameObject coin = Instantiate(coinPrefab, uiCanvas.transform);
            coin.transform.position = screenPosition;

            CoinAnimation coinAnim = coin.GetComponent<CoinAnimation>();
            if (coinAnim != null)
            {
                coinAnim.AnimateToTarget(coinTargetPoint);
            }
        }
    }
}