using System.Collections;
using UnityEngine;

public class VisualDash : MonoBehaviour
{
    [SerializeField] private float animTime = 0.25f;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OnDash()
    {
        StartCoroutine(DashAnimation());
    }

    private IEnumerator DashAnimation()
    {
        // squish
        Vector3 newScale = Vector3.one;
        newScale.y = 0.8f;
        this.transform.localScale = newScale;
        float modifier = spriteRenderer.flipX ? -1.0f : 1.0f;
        this.transform.Rotate(0, 0, 20.0f * modifier);

        yield return new WaitForSeconds(animTime);

        this.transform.localScale = Vector3.one;
        this.transform.rotation = Quaternion.identity;
    }
}
