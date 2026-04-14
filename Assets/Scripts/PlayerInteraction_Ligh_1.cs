using UnityEngine;

public class PlayerInteraction_Light_1 : MonoBehaviour
{
    public float interactDistance = 3f; // дистанція взаємодії

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactDistance))
            {
                if (hit.collider.CompareTag("LightSwitch"))
                {
                    // Беремо сам об'єкт вимикача
                    GameObject switchObj = hit.collider.gameObject;

                    // Знаходимо лампу тільки всередині цього вимикача
                    Light lamp = switchObj.GetComponentInChildren<Light>();

                    // Знаходимо аніматор тільки на цьому вимикачі
                    Animator anim = switchObj.GetComponent<Animator>();

                    if (lamp != null)
                    {
                        lamp.enabled = !lamp.enabled; // перемикаємо світло
                    }

                    if (anim != null)
                    {
                        anim.SetTrigger("Toggle"); // запускає анімацію
                    }
                }
            }
        }
    }
}
