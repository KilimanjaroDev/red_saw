using UnityEngine;

public class RotatePreview : MonoBehaviour {
    [Header("Налаштування обертання")]
    public float rotationSpeed = 30f;          // швидкість у градусах за секунду
    public Vector3 rotationAxis = Vector3.up;  // вісь обертання (за замовчуванням по Y)

    void Update() {
        // Використовуємо unscaledDeltaTime, щоб обертання йшло незалежно від Time.timeScale
        transform.Rotate(rotationAxis, rotationSpeed * Time.unscaledDeltaTime, Space.World);
    }
}
