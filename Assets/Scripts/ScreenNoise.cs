using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ScreenNoise : MonoBehaviour
{
    [Range(0f, 1f)]
    public float noiseIntensity = 0.2f; // регулятор зернистості

    private Texture2D noiseTexture;

    void Start()
    {
        noiseTexture = new Texture2D(64, 64); // маленька текстура шуму
        noiseTexture.wrapMode = TextureWrapMode.Repeat;
    }

    void OnGUI()
    {
        // генеруємо шум кожен кадр
        for (int y = 0; y < noiseTexture.height; y++)
        {
            for (int x = 0; x < noiseTexture.width; x++)
            {
                float value = Random.value * noiseIntensity;
                noiseTexture.SetPixel(x, y, new Color(value, value, value));
            }
        }
        noiseTexture.Apply();

        // малюємо поверх екрану
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), noiseTexture);
    }
}
