using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour {
    public static InventoryManager instance;   
    public AudioSource audioSource;            
    private List<ItemEntry> items = new List<ItemEntry>(); 
    private bool isOpen = false;

    [Header("UI елементи інвентаря")]
    public GameObject inventoryUI;     
    public RawImage previewImage;      
    public TextMeshProUGUI descriptionText; 
    public Transform itemsPanel;       
    public GameObject itemTemplate;    // твій “сірий квадрат” у сцені

    [Header("Курсор та приціл")]
    private CrosshairDot crosshairDot;
    public Texture2D customCursor;
    public Vector2 cursorHotspot = Vector2.zero;

    [Header("Заглушка NONE (налаштовується в інспекторі)")]
    public Sprite noneIcon;
    public string noneDescription = "Порожній слот";
    public Camera nonePreviewCamera;


    private ItemEntry selectedItem;

    void Awake() {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        crosshairDot = FindObjectOfType<CrosshairDot>();

        if (inventoryUI != null) inventoryUI.SetActive(false);

        items.Clear();

        // робимо з itemTemplate наш NONE
        SetupNoneSlot();
    }

    private void SetupNoneSlot() {
        ItemEntry noneItem = new ItemEntry("NONE", noneIcon, noneDescription, nonePreviewCamera);
        items.Add(noneItem);

        // оновлюємо UI для заглушки
        if (itemTemplate != null) {
            Image iconImage = itemTemplate.GetComponentInChildren<Image>();
            if (iconImage != null && noneIcon != null) iconImage.sprite = noneIcon;

            Button btn = itemTemplate.GetComponent<Button>();
            if (btn != null) btn.onClick.AddListener(() => SelectItem(noneItem));
        }

        SelectItem(noneItem); // одразу показуємо заглушку
    }

    // додає реальний предмет у список
    public void AddItem(string itemName, Sprite icon = null, string description = "", Camera previewCamera = null) {
        ItemEntry newItem = new ItemEntry(itemName, icon, description, previewCamera);
        items.Add(newItem);
        Debug.Log("Item added: " + itemName);

        if (audioSource != null) audioSource.Play();

        GameObject newSlot = Instantiate(itemTemplate, itemsPanel);
        newSlot.SetActive(true);

        Image iconImage = newSlot.GetComponentInChildren<Image>();
        if (iconImage != null && icon != null) iconImage.sprite = icon;

        Button btn = newSlot.GetComponent<Button>();
        if (btn != null) btn.onClick.AddListener(() => SelectItem(newItem));

        SelectItem(newItem); // одразу показуємо новий предмет
    }

    public void SelectItem(ItemEntry item) {
        selectedItem = item;
        if (descriptionText != null) descriptionText.text = item.description;
        if (previewImage != null && item.previewCamera != null) previewImage.texture = item.previewCamera.targetTexture;
        Debug.Log("Selected item: " + item.itemName);
    }

    void Update() {
        if (Input.GetKeyDown(KeyCode.Tab)) {
            if (!isOpen) OpenInventory();
            else CloseInventory();
        }
    }

    public void OpenInventory() {
        isOpen = true;
        Time.timeScale = 0; 
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;  

        if (crosshairDot != null) crosshairDot.enabled = false;
        if (customCursor != null) Cursor.SetCursor(customCursor, cursorHotspot, CursorMode.Auto);
        if (inventoryUI != null) inventoryUI.SetActive(true);

        Debug.Log("Inventar is opened. Items count: " + items.Count);
    }

    public void CloseInventory() {
        isOpen = false;
        Time.timeScale = 1; 
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;  

        if (crosshairDot != null) crosshairDot.enabled = true;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        if (inventoryUI != null) inventoryUI.SetActive(false);

        Debug.Log("Inventar Closed");
    }
}

public class ItemEntry {
    public string itemName;
    public Sprite icon;
    public string description;
    public Camera previewCamera;

    public ItemEntry(string name, Sprite iconSprite, string desc, Camera cam) {
        itemName = name;
        icon = iconSprite;
        description = desc;
        previewCamera = cam;
    }
}
