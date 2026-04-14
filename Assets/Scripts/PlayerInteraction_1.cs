using UnityEngine;

public class PlayerInteraction_1 : MonoBehaviour
{
    public float interactDistance = 3f; // дистанція взаємодії

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Створюємо промінь від камери вперед
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactDistance))
            {
                // Перевіряємо, чи об'єкт має тег Door
                if (hit.collider.CompareTag("Door"))
                {
                    Animator anim = hit.collider.GetComponent<Animator>();
                    if (anim != null)
                    {
                        anim.SetTrigger("Toggle"); // запускає перехід між Open/Close
                    }
                }

                // Перевіряємо, чи об'єкт має компонент PickupItem (наприклад, ключ)
                PickupItem pickup = hit.collider.GetComponent<PickupItem>();
                if (pickup != null)
                {
                    pickup.PickUp(); // викликає метод підбирання
                }
            }
        }
    }
}
