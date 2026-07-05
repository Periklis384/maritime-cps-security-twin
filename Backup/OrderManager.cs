using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderManager : MonoBehaviour
{
    public TextMeshProUGUI monitorText;
    public Button completeOrderButton;

    private Queue<string> orders = new Queue<string>();

    void Start()
    {
        // Example orders
        orders.Enqueue("Component A → Box B");
        orders.Enqueue("Component B → Box A");
        orders.Enqueue("Component C → Box D");
        UpdateMonitor();

        completeOrderButton.onClick.AddListener(CompleteOrder);
    }

    public void CompleteOrder()
    {
        if (orders.Count > 0)
            orders.Dequeue();

        UpdateMonitor();
    }

    void UpdateMonitor()
    {
        monitorText.text = orders.Count > 0
            ? $"Next Order:\n{orders.Peek()}"
            : "All Orders Completed!";
    }
}