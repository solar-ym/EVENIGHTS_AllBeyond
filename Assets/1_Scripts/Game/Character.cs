using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;
using static Enemy;
using static UnityEngine.UI.Image;

public class Character : GameEntity
{
    [Header("Movement")]
    [SerializeField] public FixedJoystick joystick;
    [SerializeField] public float movementSpeed = 2.5f;
    [SerializeField] private float trackDistance = 1.5f;
    [SerializeField] private float enemyTrackDistance = 1.5f;
    [SerializeField] private float distanceBuffer = 1.5f;
    [SerializeField] private float moveLockDuration = 1.0f;
    [SerializeField] public float dashSpeed = 2.5f;

    [Header("Selection")]
    public bool isSelected = false;

    // Visuals
    public SpriteRenderer spriteRenderer;
    protected Animator animator;

    // Stats
    [Header("Starting Stats")]
    [SerializeField] private int startingHealth = 100;
    [SerializeField] private int startingAttack = 5;
    [SerializeField] private int startingMagic = 5;
    [SerializeField] private int startingResist = 5;
    [SerializeField] public int sp = 0;

    // Skill levels
    [Header("Skill Levels")]
    public int skillLevel = 0;
    public int eveLevel = 0;

    // Movement
    [Header("View Only")]
    public bool isMoving = false;
    public bool movementLock = false;
    protected Player activePlayer;
    public GameObject target;
    private float lockTime = 0.0f;
    private InputSystem_Actions INSYSACTIONS;
    private VisualDash visDash;

    [Header("Visual Refs")]
    [SerializeField] private Image healthCircle;
    private VisualShadow shadow;

    // Internal CD
    protected float internalNormalCD = 0.0f;
    protected float internalSkillCD = 0.0f;
    protected float internalEveCD = 0.0f;

    private bool dashing = false;

    private Rigidbody2D rb;

    // Pathfinding
    private Vector3 lastPos = Vector3.zero;
    LayerMask obstacleLayer;
    private bool takeDetour = false;

    private void Awake()
    {
        INSYSACTIONS = new InputSystem_Actions();
    }
    protected override void Start()
    {
        base.Start();

        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        shadow = GetComponentInChildren<VisualShadow>();
        rb = GetComponent<Rigidbody2D>();

        activePlayer = GetComponentInParent<Player>();

        visDash = GetComponentInParent<VisualDash>();   

        health = startingHealth;
        attack = startingAttack;
        magic = startingMagic;
        resist = startingResist;
        speed = movementSpeed;

        currentHP = health;

        originalSpeed = speed;

        lastPos = this.transform.position;
        obstacleLayer = LayerMask.NameToLayer("Obstacle");
    }

    private void OnEnable()
    {
        INSYSACTIONS.Player.Enable();
    }

    protected override void Update()
    {
        // Death check
        if (state == ENTITY_STATE.dead) return;

        base.Update();

        if (currentHP <= 0) Die();

        // Cooldown timers
        if (internalNormalCD < 50f) internalNormalCD += Time.deltaTime;
        if (internalSkillCD < 50f) internalSkillCD += Time.deltaTime;
        if (internalEveCD < 50f) internalEveCD += Time.deltaTime;

        if (movementLock) {
            lockTime += Time.deltaTime;
            if (lockTime > moveLockDuration)
            {
                movementLock = false;
                lockTime = 0.0f;
            }
            return;
        } 

        if (!isSelected)
        {
            if (!activePlayer.inCombat)
            {
                target = activePlayer.GetActiveCharacter().gameObject;
            }
            else
            {
                FindEnemyTarget();
            }
            TrackActiveTarget();
            animator.SetBool("isMoving", isMoving);
            return;
        }

        // Defaults to this if this char is selected
        MoveCharacter();
    }

    public virtual void MoveCharacter()
    {
        isMoving = joystick.isDragging || INSYSACTIONS.Player.Move.ReadValue<Vector2>() != Vector2.zero;
        bool insysActionMoving = INSYSACTIONS.Player.Move.ReadValue<Vector2>() != Vector2.zero;
        animator.SetBool("isMoving", isMoving);

        if (isMoving && !dashing)
        {
            if (activePlayer.inCombat && target != null)
            {
                Vector3 targetDir = target.transform.position - this.transform.position;

                spriteRenderer.flipX = targetDir.x > 0 ? true : false;
            }
            else
            {
                if (insysActionMoving)
                {
                    spriteRenderer.flipX = INSYSACTIONS.Player.Move.ReadValue<Vector2>().x > 0 ? true : false;
                } else
                {
                    spriteRenderer.flipX = joystick.Direction.x > 0 ? true : false;
                }
            }

            Vector3 newDir = Vector3.zero;
            if (!insysActionMoving)
            {
                newDir = joystick.GetDirAsVec3();
            }
            else
            {
                Vector2 vec2Dir = INSYSACTIONS.Player.Move.ReadValue<Vector2>();
                newDir = new Vector3(vec2Dir.x, vec2Dir.y, 0.0f);
            }

            newDir.Normalize();

            newDir *= PersistentValues.speedMultiplier;
            rb.AddForce(newDir * speed * Time.deltaTime);
        }
    }

    protected virtual void TrackActiveTarget() 
    {
        if (target == null) return;

        bool insysActionMoving = INSYSACTIONS.Player.Move.ReadValue<Vector2>() != Vector2.zero;
        Vector3 trackPos = target.transform.position;
        Vector3 newDir = FindNewDirection(trackPos);

        newDir.Normalize();

        spriteRenderer.flipX = newDir.x > 0 ? true : false;

        float dist = activePlayer.inCombat ? enemyTrackDistance : trackDistance;
        float distanceToTarget = Vector2.Distance(trackPos, this.transform.position);
        Vector3 minDistance = transform.position - trackPos;

        if (distanceToTarget >= dist)
        {
            rb.AddForce(newDir * speed * Time.deltaTime * PersistentValues.speedMultiplier);
            isMoving = true;
        }
        else if (activePlayer.inCombat && distanceToTarget < enemyTrackDistance - distanceBuffer ||
            !activePlayer.inCombat && distanceToTarget < trackDistance/2 - distanceBuffer)
        {
            newDir *= -1;
            rb.AddForce(newDir * speed * Time.deltaTime * PersistentValues.speedMultiplier);
            isMoving = true;
        }
        else if (!joystick.isDragging && !activePlayer.inCombat && !insysActionMoving)
        {
            isMoving = false;
            spriteRenderer.flipX = activePlayer.GetActiveIsFlipped();
        }

    }

    private Vector3 FindNewDirection(Vector3 trackPos)
    {
        lastPos = this.transform.position;
        Vector3 headPos = lastPos + new Vector3(0.0f, 0.5f);
        Vector3 feetPos = lastPos + new Vector3(0.0f, -0.5f);
        Vector3 newDir = Vector3.zero;
        newDir = trackPos - this.transform.position;

        RaycastHit2D hit1 = Physics2D.Raycast(headPos, newDir, PersistentValues.agreeableDistance, LayerMask.GetMask("Obstacle"));
        RaycastHit2D hit2 = Physics2D.Raycast(feetPos, newDir, PersistentValues.agreeableDistance, LayerMask.GetMask("Obstacle"));
            
        if (hit1 || hit2)
        {
            for (int i = 0; i < 5 && (hit1 || hit2); i++)
            {
                newDir = new Vector3 (-newDir.y, newDir.x, newDir.z);   // dis just turns them 90 degrees..
                hit1 = Physics2D.Raycast(headPos, newDir, PersistentValues.agreeableDistance, LayerMask.GetMask("Obstacle"));
                hit2 = Physics2D.Raycast(feetPos, newDir, PersistentValues.agreeableDistance, LayerMask.GetMask("Obstacle"));

                Debug.DrawRay(headPos, newDir * PersistentValues.agreeableDistance, hit1 ? Color.green : Color.red);
                Debug.DrawRay(feetPos, newDir * PersistentValues.agreeableDistance, hit2 ? Color.green : Color.red);
            }
        }

        return newDir;
    }

    public bool GetFlipped()
    {
        return spriteRenderer.flipX;
    }

    public void Dash()
    {
        bool insysActionMoving = INSYSACTIONS.Player.Move.ReadValue<Vector2>() != Vector2.zero;

        Vector3 dashDirection = Vector3.zero;

        if (insysActionMoving)
        {
            Vector2 vec2Dir = INSYSACTIONS.Player.Move.ReadValue<Vector2>();
            dashDirection = new Vector3(vec2Dir.x, vec2Dir.y, 0.0f);
        } else
        {
            dashDirection = joystick.GetDirAsVec3();
        }

        visDash.OnDash();
        rb.AddForce(dashDirection * dashSpeed * PersistentValues.speedMultiplier);

        dashing = true;

        StartCoroutine(WaitDash());
    }

    private IEnumerator WaitDash()
    {
        yield return new WaitForSeconds(0.8f);

        dashing = false;
    }

    // COMBAT -----------------------------------------------------------------------
    public List<Collider2D> enemiesInRange = new List<Collider2D>();
    void FixedUpdate()
    {
        enemiesInRange.RemoveAll(x => x.gameObject.GetComponent<GameEntity>().state == ENTITY_STATE.dead);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!enemiesInRange.Contains(collision) && collision.gameObject.CompareTag("Enemy") && !collision.isTrigger)
        {
            if (collision.gameObject.GetComponent<Enemy>().state != Enemy.ENTITY_STATE.dead) enemiesInRange.Add(collision);
        }
    }

    public virtual void FindEnemyTarget() { }
    public virtual void UseNormalAttack() {
        FindEnemyTarget();
        movementLock = true;

        ResetAnimTriggers();
        animator.SetTrigger("Normal");
    }
    public virtual void UseEve() 
    {
        FindEnemyTarget();
        movementLock = true;

        ResetAnimTriggers();
        animator.SetTrigger("Eve");
    }
    public virtual void UseSkill() {
        FindEnemyTarget();
        movementLock = true;

        ResetAnimTriggers();
        animator.SetTrigger("Skill");
    }

    public void StartCombat()
    {
        activePlayer.inCombat = true;
    }
    public void EndCombat()
    {
        activePlayer.inCombat = false;
    }

    protected virtual void Die()
    {
        spriteRenderer.color = Color.gray;
        //ResetAllTriggers();
        isMoving = false;
        animator.SetBool("isMoving", isMoving);
        target = null;

        state = ENTITY_STATE.dead;
        //animator.SetTrigger("Die");
    }

    public virtual void Revive()
    {
        spriteRenderer.color = Color.white;
        //ResetAllTriggers();

        state = ENTITY_STATE.idle;
        //animator.SetTrigger("Die");
    }

    // STAT MANIP -------------------------------------------------------------------
    public void LevelUp()
    {
        health = Mathf.FloorToInt(health * (1 + 0.1f));
        AlterSP(10);

        for (int i = 0; i < 5; i++)
        {
            int stat = Random.Range(0, 4);
            int raiseVal = Random.Range(1, 5);
            STATS target = (STATS)(stat);

            AlterStat(target, raiseVal);
        }
    }

    public override void AlterHP(int val)
    {
        base.AlterHP(val);
        healthCircle.fillAmount = currentHP / (float)health;
    }

   public void AlterSP(int val)
    {
        sp += val;
    }

    public override void ClearSpdDebuff() {
        speed = movementSpeed;
    }

    // Getters
    public float GetNormalCD()
    {
        return internalNormalCD;
    }
    public float GetSkillCD()
    {
        return internalSkillCD;
    }
    public float GetEveCD()
    {
        return internalEveCD;
    }

    // Other

    protected void ResetAnimTriggers()
    {
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.type == AnimatorControllerParameterType.Trigger)
            {
                animator.ResetTrigger(param.name);
            }
        }
    }

    // Enums

    public enum DISPLAY_STATS
    {
        atk = 0,
        mag,
        res,
        maxHP,
        sp,
        spd,
        dashSpd
    }

    // Clean Up

    private void OnDisable()
    {
        INSYSACTIONS.Player.Disable();
    }
}
