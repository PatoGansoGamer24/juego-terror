using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public Sprite itemIcon;
    public string itemName; // Nombre del objeto que se mostrará

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ItemCollector collector = other.GetComponent<ItemCollector>();
            if (collector != null)
            {
                // Ahora pasamos también el nombre del objeto
                collector.PreparePickup(itemIcon, gameObject, itemName);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ItemCollector collector = other.GetComponent<ItemCollector>();
            if (collector != null)
            {
                collector.CancelPickup(gameObject);
            }
        }
    }
}
