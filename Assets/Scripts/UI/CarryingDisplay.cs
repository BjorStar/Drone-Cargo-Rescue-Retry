using UnityEngine;
using TMPro;

public class DeliveryCounter : MonoBehaviour
{
    public GameManager gameManager;
    public TextMeshProUGUI text;

    void Update()
    {
        if (gameManager == null || text == null) return;

        // You'll need to expose the count from GameManager
        text.text = "Delivered: " + gameManager.DeliveredCount + " / " + gameManager.totalCrates;
    }
}