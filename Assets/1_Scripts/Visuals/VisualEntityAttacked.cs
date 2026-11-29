using System.Collections;
using UnityEngine;

public class VisualEntityAttacked : MonoBehaviour
{
    [SerializeField] private Color dmgFlashColor = Color.white;
    [SerializeField] private float flashTime = 0.25f;

    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OnHit()
    {
        StartCoroutine(InternalOnHit());
    }

    private IEnumerator InternalOnHit()
    {
        SetFlashColor();

        // squish
        Vector3 newScale = Vector3.one;
        newScale.x = 0.9f;
        this.transform.localScale = newScale;
        this.transform.Rotate(0, 0, 5.0f);

        // flash
        float currentFlashAmt = 0f;
        float time = 0f;

        while (time < flashTime)
        {
            time += Time.deltaTime;
            currentFlashAmt = Mathf.Lerp(1f, 0f, (time / flashTime));

            spriteRenderer.material.SetFloat("_Flash_Amount", currentFlashAmt);

            yield return null;
        }

        this.transform.localScale = Vector3.one;
        this.transform.rotation = Quaternion.identity;
    }

    // Flash
    private void SetFlashColor()
    {
        spriteRenderer.material.SetColor("_Flash_Color", dmgFlashColor);
    }
}
