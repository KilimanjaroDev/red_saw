using UnityEngine;

public class CrosshairDot : MonoBehaviour
{
    [System.Serializable]
    public class SightSettings
    {
        public Color color = Color.white;
        [Range(2f, 20f)]
        public float size = 6f;
    }

    [Header("Common Sight")]
    public SightSettings CommonSight = new SightSettings();

    [Header("Usable Sight")]
    public SightSettings UsableSight = new SightSettings();

    private Texture2D dotTexture;
    private Color currentColor;
    private float currentSize;

    void Start()
    {
        dotTexture = new Texture2D(1, 1);
        SetSight(CommonSight);
    }

    void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 3f))
        {
            if (hit.collider.GetComponent<Interactable>() != null)
            {
                SetSight(UsableSight);
            }
            else
            {
                SetSight(CommonSight);
            }
        }
        else
        {
            SetSight(CommonSight);
        }
    }

    void OnGUI()
    {
        float x = (Screen.width - currentSize) / 2;
        float y = (Screen.height - currentSize) / 2;
        GUI.DrawTexture(new Rect(x, y, currentSize, currentSize), dotTexture);
    }

    void SetSight(SightSettings sight)
    {
        if (currentColor != sight.color || currentSize != sight.size)
        {
            currentColor = sight.color;
            currentSize = sight.size;
            dotTexture.SetPixel(0, 0, currentColor);
            dotTexture.Apply();
        }
    }
}
