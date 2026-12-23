using UnityEngine;
using UnityEngine.UI;

public class OxygenEffect : MonoBehaviour
{
    public Color effectColor = new Color(0f, 0.03f, 0.12f, 1f); // очень тёмный синий (для чёрного поставь 0, 0, 0)
    public float startAt = 0.7f;     // с какой доли кислорода начинает темнеть (0.5 = с половины)
    public float maxAlpha = 0.1f;   // насколько темно при нуле кислорода (от 0 до 1)
    public float smooth = 3f;        // плавность: чем больше число, тем быстрее меняется
    public int sortingOrder = -110;  // порядок слоя: ниже худа

    PlayerCondition playerCondition;
    Image image;
    float alpha;

    void Start()
    {
        playerCondition = FindFirstObjectByType<PlayerCondition>();

        // создаём слой интерфейса на весь экран
        GameObject canvasObject = new GameObject("OxygenCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        // картинка на весь экран: в центре прозрачно, к краям темнее
        GameObject imageObject = new GameObject("OxygenImage");
        imageObject.transform.SetParent(canvasObject.transform, false);
        image = imageObject.AddComponent<Image>();
        image.raycastTarget = false;
        image.sprite = MakeVignetteSprite();

        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        image.color = new Color(effectColor.r, effectColor.g, effectColor.b, 0f);
    }

    void Update()
    {
        if (playerCondition == null) return;

        // сколько кислорода: 1 = полный, 0 = пусто
        float oxygen = playerCondition.CurrentOxygen / playerCondition.MaxOxygen;

        // насколько сильно темнить: 0 пока кислорода много, 1 когда его нет
        float strength = 0f;
        if (oxygen < startAt)
        {
            strength = 1f - oxygen / startAt;
        }

        // плавно подтягиваем яркость к нужному значению
        float target = Mathf.Sqrt(strength) * maxAlpha;
        alpha = Mathf.Lerp(alpha, target, smooth * Time.deltaTime);

        image.color = new Color(effectColor.r, effectColor.g, effectColor.b, alpha);
    }

    // рисуем картинку: в центре прозрачно, к краям всё темнее
    Sprite MakeVignetteSprite()
    {
        int size = 128;
        Texture2D texture = new Texture2D(size, size);
        texture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x / (size - 1f)) * 2f - 1f;
                float dy = (y / (size - 1f)) * 2f - 1f;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                float a = Mathf.Clamp01((distance - 0.1f) / 0.6f);

                texture.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }
}