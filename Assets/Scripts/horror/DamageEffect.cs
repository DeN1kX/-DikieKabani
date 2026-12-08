using UnityEngine;
using UnityEngine.UI;

public class DamageEffect : MonoBehaviour
{
    public Color effectColor = new Color(0.8f, 0f, 0f, 1f); // цвет эффекта (тёмно-красный)
    public float maxAlpha = 0.8f;   // насколько яркая вспышка (от 0 до 1)
    public float fadeSpeed = 1.5f;  // как быстро гаснет (больше число = быстрее)
    public int sortingOrder = -100; // порядок слоя: чем меньше число, тем ниже (под худом)

    Image image;
    float alpha;

    void Start()
    {
        // создаём слой интерфейса на весь экран
        GameObject canvasObject = new GameObject("DamageCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        // красная картинка на весь экран
        GameObject imageObject = new GameObject("DamageImage");
        imageObject.transform.SetParent(canvasObject.transform, false);
        image = imageObject.AddComponent<Image>();
        image.raycastTarget = false;
        image.sprite = MakeVignetteSprite();

        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        // сначала невидимая
        image.color = new Color(effectColor.r, effectColor.g, effectColor.b, 0f);
    }

    void Update()
    {
        // плавно гасим эффект
        if (alpha > 0)
        {
            alpha = alpha - fadeSpeed * Time.deltaTime;
            if (alpha < 0)
            {
                alpha = 0;
            }
            image.color = new Color(effectColor.r, effectColor.g, effectColor.b, alpha);
        }
    }

    // вызываем, когда нужно показать вспышку
    public void Flash()
    {
        alpha = maxAlpha;
    }

    // рисуем картинку: в центре прозрачно, к краям всё краснее
    Sprite MakeVignetteSprite()
    {
        int size = 128;
        Texture2D texture = new Texture2D(size, size);
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // координаты от -1 до 1, центр = 0
                float dx = (x / (size - 1f)) * 2f - 1f;
                float dy = (y / (size - 1f)) * 2f - 1f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                // до 0.5 прозрачно, дальше постепенно непрозрачнее
                float a = Mathf.Clamp01((distance - 0.6f) / 0.7f);
                a = a * a;

                texture.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}