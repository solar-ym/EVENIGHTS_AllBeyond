using UnityEngine;

public class CharacterVisualAnchor : MonoBehaviour
{
    public ViewableObj characterToFollow;
    public GameObject icon;
    public GameObject arrow;

    private RectTransform rectTransform;

    private bool isOn = true;
    private float iconWidth = 0.0f;
    private float iconHeight = 0.0f;

    private void Start()
    {
        rectTransform = icon.GetComponent<RectTransform>();
        iconWidth = rectTransform.rect.width/2;
        iconHeight = rectTransform.rect.height/2;
    }

    private void Update()
    {
        if (!characterToFollow.IsWithinViewPort())
        {
            if (!isOn) TurnOn();
            this.transform.position = CalcNewPos();
            arrow.transform.rotation = CalcArrowRotation();
            
        } else
        {
            if (isOn) TurnOff();
        }
    }

    private void TurnOn()
    {
        isOn = true;
        icon.SetActive(true);
        arrow.SetActive(true);
    }

    private void TurnOff()
    {
        isOn = false;
        icon.SetActive(false);
        arrow.SetActive(false);
    }

    // Helpers

    private Vector3 CalcNewPos()
    {
        Vector3 pos = characterToFollow.gameObject.transform.position;
        Vector3 newPos = Camera.main.WorldToScreenPoint(pos);

        newPos = Camera.main.WorldToScreenPoint(pos);

        newPos.x = Mathf.Clamp(newPos.x, 0.0f + iconWidth, Camera.main.scaledPixelWidth - iconWidth);
        newPos.y = Mathf.Clamp(newPos.y, 0.0f + iconHeight, Camera.main.scaledPixelHeight - iconHeight);

        return newPos;
    }

    private Quaternion CalcArrowRotation()
    {
        Vector3 rotation = Vector3.one;

        rotation = Camera.main.transform.position - characterToFollow.gameObject.transform.position;
        rotation.Normalize();

        float angle = (Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg) + 90.0f;

        return Quaternion.Euler(0, 0, angle);
    }

    private void ScaleIcon()
    {
        float distance = Vector3.Distance(Camera.main.transform.position, characterToFollow.gameObject.transform.position);
    }
}
