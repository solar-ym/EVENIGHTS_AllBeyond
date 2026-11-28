using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ActionBarController : MonoBehaviour
{
    [SerializeField] private List<GameObject> charActions = new List<GameObject>();
    private InputSystem_Actions INSYSACTIONS;

    private void Awake()
    {
        INSYSACTIONS = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        INSYSACTIONS.Player.Enable();

        INSYSACTIONS.Player.Switch1.performed += SwitchToAndromeda;
        INSYSACTIONS.Player.Switch2.performed += SwitchToClaure;
        INSYSACTIONS.Player.Switch3.performed += SwitchToShai;
    }

    // ACTIVE CHAR SWITCH -----------------------------------
    public void SwitchToAndromeda(InputAction.CallbackContext context)
    {
        DisableAllExcept(0);
    }
    public void SwitchToClaure(InputAction.CallbackContext context)
    {
        DisableAllExcept(1);
    }
    public void SwitchToShai(InputAction.CallbackContext context)
    {
        DisableAllExcept(2);
    }

    public void DisableAllExcept(int i)
    {
        for (int j = 0; j < charActions.Count; j++)
        {
            if (j == i) charActions[j].SetActive(true);
            else charActions[j].SetActive(false);
        }
    }

    private void OnDisable()
    {
        INSYSACTIONS.Player.Switch1.performed -= SwitchToAndromeda;
        INSYSACTIONS.Player.Switch2.performed -= SwitchToClaure;
        INSYSACTIONS.Player.Switch3.performed -= SwitchToShai;

        INSYSACTIONS.Player.Disable();
    }
}
