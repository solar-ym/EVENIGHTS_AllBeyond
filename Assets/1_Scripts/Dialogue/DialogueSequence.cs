using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueSequence : MonoBehaviour
{
    [Header("Config")]
    public float dialogueOffset = 2.0f;
    public float dialogueEnterDelay = 0.5f;
    private bool startIfCharInRange = true;

    [Header("Dialogue")]
    public List<string> dialogueList = new List<string>();

    [Header("References")]
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TextMeshProUGUI text;

    private bool active = false;
    private bool complete = false;

    private int currentIndex = 0;

    private InputSystem_Actions INSYSACTIONS;
    private int collisions = 0;

    private void Awake()
    {
        INSYSACTIONS = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        INSYSACTIONS.UI.Enable();

        INSYSACTIONS.UI.RightClick.performed += Proceed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Character") && !collision.isTrigger)
        {
            collisions++;

            if (active || complete) return;

            if (startIfCharInRange)
            {
                StartSequence();
            }
        } 
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Character") && !collision.isTrigger)
        {
            if (collisions > 0) collisions--;
        }
    }

    public void StartSequence()
    {
        if (active || collisions == 0) return;

        dialogueBox.SetActive(true);
        text.text = dialogueList[0];
        currentIndex = 0;
        StartCoroutine(EnterDialogue());

        active = true;
    }

    public void EndSequence()
    {
        Debug.Log("Dialogue sequence complete");

        dialogueBox.SetActive(false);
        text.text = "";

        active = false;
        complete = true;
    }

    public void Proceed(InputAction.CallbackContext context)
    {
        if (collisions == 0) return;

        if (!dialogueBox.activeInHierarchy)
        {
            StartSequence();
        } else
        {
            InternalProceed();
        }
    }

    public void InternalProceed()
    {
        currentIndex++;

        if (currentIndex >= dialogueList.Count)
        {
            EndSequence();
            return;
        }

        text.text = dialogueList[currentIndex];
        StartCoroutine(EnterDialogue());

    }

    private IEnumerator EnterDialogue()
    {
        Color color = text.color;
        color.a = 0;

        Vector3 pos = text.GetComponent<RectTransform>().localPosition;
        Debug.Log(pos);
        float offset = -dialogueOffset;
        Debug.Log(offset);
        pos.y = offset;

        text.color = color;
        text.gameObject.transform.position = pos;

        float currentTime = 0f;
        float progress = 0f;

        while (currentTime < dialogueEnterDelay)
        {
            currentTime += Time.deltaTime;
            progress = Mathf.Clamp01(currentTime / dialogueEnterDelay);

            color.a = Mathf.Lerp(0.0f, 1.0f, progress);
            pos.y = Mathf.Lerp(offset, 0.0f, progress);

            text.color = color;
            text.GetComponent<RectTransform>().localPosition = pos;

            yield return null;
        }

        yield return null;
    }

    private void OnDisable()
    {
        active = false;

        INSYSACTIONS.UI.RightClick.performed -= Proceed;
        INSYSACTIONS.UI.Disable();
    }
}
