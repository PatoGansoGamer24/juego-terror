using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ItemCollector : MonoBehaviour
{
    public GameObject pickupPanel;
    public TextMeshProUGUI pickupText;
    public string inventorySceneName = "InventarioScene";

    private Sprite itemToCollect;
    private GameObject itemObject;
    private string itemNameToShow;
    private bool inventoryOpen = false;

    void Start()
    {
        pickupPanel.SetActive(false);
    }

    void Update()
    {
        // Abrir o cerrar inventario con C
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (!inventoryOpen)
            {
                // Cargar inventario sin cerrar la escena del juego
                SceneManager.LoadScene(inventorySceneName, LoadSceneMode.Additive);
                Time.timeScale = 0f; // Pausar juego
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                inventoryOpen = true;
            }
            else
            {
                // Descargar la escena del inventario
                SceneManager.UnloadSceneAsync(inventorySceneName);
                Time.timeScale = 1f; // Reanudar juego
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                inventoryOpen = false;
            }
        }

        // Recoger objeto
        if (itemToCollect != null && Input.GetKeyDown(KeyCode.E))
        {
            InventoryUI.instance.AddItem(itemToCollect);
            Destroy(itemObject);
            pickupPanel.SetActive(false);
            itemToCollect = null;
            itemObject = null;
            itemNameToShow = null;
        }
    }

    public void PreparePickup(Sprite itemSprite, GameObject sourceObject, string itemName)
    {
        itemToCollect = itemSprite;
        itemObject = sourceObject;
        itemNameToShow = itemName;

        pickupText.text = $"Presiona <b>E</b> para recoger <color=yellow>{itemNameToShow}</color>";
        pickupPanel.SetActive(true);
    }

    public void CancelPickup(GameObject sourceObject)
    {
        if (sourceObject == itemObject)
        {
            itemToCollect = null;
            itemObject = null;
            itemNameToShow = null;
            pickupPanel.SetActive(false);
        }
    }
}
