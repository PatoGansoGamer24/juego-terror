using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI instance;

    [Header("Datos del inventario")]
    public List<Sprite> items = new List<Sprite>(); // Los ítems recogidos

    [Header("UI dinámica")]
    public GameObject inventoryPanel;
    public List<GameObject> itemSlots = new List<GameObject>();

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Persistente
        }
        else
        {
            Destroy(gameObject); // Evita duplicados
        }
    }

    public void AddItem(Sprite itemSprite)
    {
        items.Add(itemSprite);
        Debug.Log($"Item agregado: {itemSprite.name}");
    }

    public void UpdateInventoryUI()
    {
        for (int i = 0; i < itemSlots.Count; i++)
        {
            Transform iconTransform = itemSlots[i].transform.Find("ItemIcon");
            if (iconTransform != null)
            {
                Image iconImage = iconTransform.GetComponent<Image>();
                if (i < items.Count)
                {
                    iconImage.sprite = items[i];
                    iconImage.color = Color.white;
                }
                else
                {
                    iconImage.sprite = null;
                    iconImage.color = new Color(1, 1, 1, 0);
                }
            }
        }
    }
}