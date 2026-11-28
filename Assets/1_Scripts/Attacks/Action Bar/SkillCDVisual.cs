using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SkillCDVisual : MonoBehaviour
{
    public enum SKILL
    {
        na,
        skill,
        eve
    };

    [Header("Config")]
    public Image fill;
    public float cooldown = 3.0f;
    public Character attachedChar;
    public SKILL skillType;

    public float timer = 0.0f;
    public bool running = true;

    private InputSystem_Actions INSYSACTIONS;

    private void Awake()
    {
        INSYSACTIONS = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        INSYSACTIONS.Player.Enable();

        switch (skillType)
        {
            case SKILL.na: 
                INSYSACTIONS.Player.Attack.performed += InSysRestartTimer;
                break;
            case SKILL.skill:
                INSYSACTIONS.Player.Skill.performed += InSysRestartTimer;
                break;
            case SKILL.eve:
                INSYSACTIONS.Player.Eve.performed += InSysRestartTimer;
                break;
        }
    }

    public void RestartTimer()
    {
        if (running) return;

        fill.fillAmount = 1;
        timer = 0.0f;
        fill.raycastTarget = true;

        running = true;
    }

    public void InSysRestartTimer(InputAction.CallbackContext context)
    {
        RestartTimer();
    }

    private void OnDisable()
    {
        switch (skillType)
        {
            case SKILL.na:
                INSYSACTIONS.Player.Attack.performed -= InSysRestartTimer;
                break;
            case SKILL.skill:
                INSYSACTIONS.Player.Skill.performed -= InSysRestartTimer;
                break;
            case SKILL.eve:
                INSYSACTIONS.Player.Eve.performed -= InSysRestartTimer;
                break;
        }

        INSYSACTIONS.Player.Disable();
    }
}
