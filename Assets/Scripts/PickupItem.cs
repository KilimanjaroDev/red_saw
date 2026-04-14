using UnityEngine;

public class PickupItem : MonoBehaviour {
    [Header("Налаштування предмета")]
    public string itemName = "Key";          // Назва предмета
    [TextArea] public string itemDescription; // Опис предмета
    public Sprite itemIcon;                  // Іконка предмета в інвентарі
    public AudioClip pickupSound;            // Звук підбору
    public Camera previewCamera;             // Камера для рендера 3D‑обертання предмета

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            PickUp();
        }
    }

    public void PickUp() {
        // Додаємо предмет у інвентар (передаємо всі дані)
        InventoryManager.instance.AddItem(itemName, itemIcon, itemDescription, previewCamera);

        // Відтворюємо звук
        if (pickupSound != null && InventoryManager.instance.audioSource != null) {
            InventoryManager.instance.audioSource.PlayOneShot(pickupSound);
        }

        // Відкриваємо інвентар
        InventoryManager.instance.OpenInventory();

        // Видаляємо предмет зі сцени
        Destroy(gameObject);
    }
}
 