using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class ActiveTracker : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] CinemachineCamera cineCamera;

    [Header("Config")]
    [SerializeField] float minOrthoSize = 6.0f;
    [SerializeField] float maxOrthoSize = 7.0f;
    [SerializeField] float distance = 3.0f;

    private bool combatMode = false;
    private bool canSwitch = true;

    private void Update()
    {
        this.transform.position = GetNewPosition();
        if (player.inCombat && !combatMode && canSwitch)
        {
            StartCoroutine(SwitchToCombatMode());
        }
        else if (!player.inCombat && combatMode && canSwitch)
        {
            StartCoroutine(SwitchToNormalMode());
        }
    }

    private Vector3 GetNewPosition()
    {
        Vector3 lookDirection;
        if (player.GetActiveCharacter().target == null || !player.inCombat)
        {
            return player.GetActiveCharacter().transform.position;
        }
        else
        {
            lookDirection = player.GetActiveCharacter().target.transform.position - player.GetActiveCharacter().transform.position;
            lookDirection.Normalize();
            return player.GetActiveCharacter().transform.position + (lookDirection * distance);
        }
    }

    private IEnumerator SwitchToCombatMode()
    {
        if (!canSwitch)
        {
            yield return null;
        }

        canSwitch = false;

        float progress = 0.0f;
        float duration = 1.5f;
        while (progress < duration)
        {
            progress += Time.unscaledDeltaTime;

            float tick = progress / duration;
            cineCamera.Lens.OrthographicSize = Mathf.Lerp(minOrthoSize, maxOrthoSize, tick);

            yield return new WaitForEndOfFrame();
        }
        combatMode = true;

        yield return new WaitForSeconds(5.0f);

        canSwitch = true;
    }

    private IEnumerator SwitchToNormalMode()
    {
        if (!canSwitch)
        {
            yield return null;
        }

        canSwitch = false;

        float progress = 0.0f;
        float duration = 1.5f;
        while (progress < duration)
        {
            progress += Time.unscaledDeltaTime;

            float tick = progress / duration;
            cineCamera.Lens.OrthographicSize = Mathf.Lerp(maxOrthoSize, minOrthoSize, tick);

            yield return new WaitForEndOfFrame();
        }

        combatMode = false;

        yield return new WaitForSeconds(5.0f);

        canSwitch = true;
    }
}
