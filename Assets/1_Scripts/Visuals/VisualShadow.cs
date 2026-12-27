using Unity.Cinemachine;
using UnityEngine;

public class VisualShadow : MonoBehaviour
{
    [SerializeField] private Color shadowColor;
    [SerializeField] private Vector3 offset;
    [SerializeField] private GameObject shadow;

    [Header("Config")]
    [SerializeField] [Range(0.0f, 1.0f)] private float shadowOpacity;
    [SerializeField] [Range(-3.0f, 1.0f)] private float shadowFalloff;
    [SerializeField] [Range(0.0f, 5.0f)] private float shadowLength;
    [Header("Note: make sure values are negative")]
    [SerializeField] private float shadowMinYPos = -0.5f;
    [SerializeField] private float shadowMidYPos = -0.8f;

    // Sprite Renderers
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer parentRenderer;
    private Transform spriteTransform;

    private float currentOffset;

    private Material material;
    void Start()
    {
        parentRenderer = transform.parent.GetComponent<SpriteRenderer>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        spriteTransform = shadow.GetComponent<Transform>();

        spriteRenderer.sprite = parentRenderer.sprite;
        spriteRenderer.flipY = true;
        material = spriteRenderer.material;

        InitializeShadow();

        currentOffset = spriteTransform.localPosition.y;
    }

    private void FixedUpdate()
    {
        AdjustShadowDirection();
        spriteRenderer.sprite = parentRenderer.sprite;
        spriteRenderer.flipX = !parentRenderer.flipX;
    }

    private void InitializeShadow()
    {
        Vector3 newScale = Vector3.one;
        newScale.y *= shadowLength;
        spriteTransform.localScale = newScale;

        spriteTransform.position += offset;

        material.SetFloat("_Opacity", shadowOpacity);
        material.SetFloat("_Falloff", shadowFalloff);
        material.SetColor("_Color", shadowColor);
    }

    // istg ill change this eventually 
    private void AdjustShadowDirection()
    {
        Vector3 direction = Vector3.one;
        direction.z *= PersistentValues.day_time * 12;
        transform.rotation = Quaternion.Euler(direction);

        Vector3 newScale = spriteTransform.localScale;
        float t = PersistentValues.day_time / 30;
        
        if (t < 0.25f)
        {
            newScale.x = Mathf.Lerp(0.5f, 1, t * 4f);
            newScale.y = Mathf.Lerp(1.5f, 0.5f, t * 4f);
        } else if (t < 0.5f)
        {
            newScale.x = Mathf.Lerp(1, 0.5f, (t - 0.25f) * 4f);
            newScale.y = Mathf.Lerp(0.5f, 1.5f, (t - 0.25f) * 4f);

        } else if (t < 0.75f)
        {
            newScale.x = Mathf.Lerp(0.5f, 1, (t - 0.5f) * 4f);
            newScale.y = Mathf.Lerp(1.5f, 0.5f, (t - 0.5f) * 4f);
        }
        else
        {
            newScale.x = Mathf.Lerp(1, 0.5f, (t - 0.75f) * 4f);
            newScale.y = Mathf.Lerp(0.5f, 1.5f, (t - 0.75f) * 4f);
        }

        Vector3 pos = spriteTransform.localPosition;

        float mag = Vector3.Magnitude(offset);
        float angle = transform.eulerAngles.z * Mathf.Deg2Rad;

        if (t < 0.25f)
        {
            newScale.x = Mathf.Lerp(0.5f, 1.5f, t * 4f);
            newScale.y = Mathf.Lerp(1.5f, 0.5f, t * 4f);

            pos.y = Mathf.Lerp(shadowMidYPos, shadowMinYPos, t * 4f);
        }
        else if (t < 0.5f)
        {
            newScale.x = Mathf.Lerp(1.5f, 0.5f, (t - 0.25f) * 4f);
            newScale.y = Mathf.Lerp(0.5f, 1.5f, (t - 0.25f) * 4f);

            pos.y = Mathf.Lerp(shadowMinYPos, shadowMidYPos, (t - 0.25f) * 4f);

        }
        else if (t < 0.75f)
        {
            newScale.x = Mathf.Lerp(0.5f, 1.5f, (t - 0.5f) * 4f);
            newScale.y = Mathf.Lerp(1.5f, 0.2f, (t - 0.5f) * 4f);

            pos.y = Mathf.Lerp(shadowMidYPos, -1 * mag, (t - 0.5f) * 4f);
        }
        else
        {
            newScale.x = Mathf.Lerp(1.5f, 0.5f, (t - 0.75f) * 4f);
            newScale.y = Mathf.Lerp(0.2f, 1.5f, (t - 0.75f) * 4f);

            pos.y = Mathf.Lerp(-1 * mag, shadowMidYPos, (t - 0.75f) * 4f);
        }


        spriteTransform.localScale = newScale;
        spriteTransform.localPosition = pos;

        direction.z += 90;
        transform.rotation = Quaternion.Euler(direction);
    }

    public void FlipSpriteX(bool val)
    {
        spriteRenderer.flipX = val;
    }
}
