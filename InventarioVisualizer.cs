using UnityEngine;
using System.Collections.Generic;

public class InventarioVisualizer : MonoBehaviour
{
    public List<GameObject> itemSlots; // Lista directamente en el inspector
    public GameObject inventoryPanel;  // Panel de inventario de la escena

    void Start()
    {
        if (InventoryUI.instance != null)
        {
            // Pasamos los slots actuales de la escena al InventoryUI
            InventoryUI.instance.itemSlots = itemSlots;

            // Refrescamos la UI
            InventoryUI.instance.UpdateInventoryUI();

            // Activamos el panel por si estaba oculto
            if (inventoryPanel != null)
                inventoryPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("No se encontró InventoryUI en la escena.");
        }
    }
}
