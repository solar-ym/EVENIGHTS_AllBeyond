using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class VisualChooseVis : MonoBehaviour
{
    [SerializeField] Color shaiColor;
    [SerializeField] Color medaColor;
    [SerializeField] Color claureColor;

    [SerializeField] List<GameObject> charButtons;

    private bool moveSafe = true;
    private int hitNewChar = -1;

    private Image img;
    private void Start()
    {
        img = GetComponent<Image>();
    }

    private void Update()
    {
        transform.Rotate(new Vector3(0.0f, 0.0f, 10.0f * Time.unscaledDeltaTime));

        if (hitNewChar >= 0 && moveSafe)
        {
            GoToChar(hitNewChar);
        }
    }

    public void GoToChar(int charIndex)
    {
        if (!moveSafe)
        {
            hitNewChar = charIndex;
            return;
        }

        hitNewChar = -1;

        Color newColor = Color.white;

        switch (charIndex)
        {
            case 0: newColor = shaiColor; break;
            case 1: newColor = medaColor; break;
            case 2: newColor = claureColor; break;
        }

        StartCoroutine(InternalMove(charIndex, newColor));
    }

    private IEnumerator InternalMove(int index, Color color)
    {
        moveSafe = false;

        Color startingColor = img.color;
        Vector3 destination = charButtons[index].transform.position;
        Vector3 start = this.transform.position;

        float progress = 0.0f;

        while (progress < 1.0f && hitNewChar < 0)
        {
            progress += 0.01f;
            Vector3 pos = start;
            start.y = Mathf.Lerp(start.y, destination.y, progress);
            this.transform.position = pos;

            img.color = Color.Lerp(startingColor, color, progress);

            yield return new WaitForSecondsRealtime(0.05f);
        }

        moveSafe = true;
    }
}
