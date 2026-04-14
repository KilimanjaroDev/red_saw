using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Light lamp1; // перше джерело світла
    public Light lamp2; // друге джерело світла (може бути пустим)
    public float interactDistance = 3f; // дистанція взаємодії

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, interactDistance))
            {
                // перевіряємо чи натиснули саме на цей вимикач
                if (hit.collider.gameObject == gameObject)
                {
                    // перемикаємо перше джерело світла
                    if (lamp1 != null)
                        lamp1.enabled = !lamp1.enabled;

                    // перемикаємо друге джерело світла
                    if (lamp2 != null)
                        lamp2.enabled = !lamp2.enabled;

                    // запускаємо анімацію (якщо є)
                    Animator anim = GetComponent<Animator>();
                    if (anim != null)
                        anim.SetTrigger("Toggle");
                }
            }
        }
    }
}
