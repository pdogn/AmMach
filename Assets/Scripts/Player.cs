using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    enum PlayerStates { idle, dash, run, air, attack}

    PlayerStates state;

    bool stateComplete;

    //public Animator animator;
    public SkeletonAnimation sp_anim;
    private Spine.AnimationState sstate;

    bool isDash;
    bool isAttack;

    //scene instanced objects
    public Rigidbody2D body;
    public BoxCollider2D groundCheck;
    public LayerMask groundMask;

    //movement properties
    public float acceleration;
    [Range(0f, 1f)]
    public float groundDecay;
    public float maxXSpeed;

    public float jumpSpeed;
    public float dashSpeed;

    //variables
    public bool grounded;
    float xInput;
    float yInput;

    float timeAttack;
    float timeAttack2;
    float timeDash;

    [SerializeField] private PlayerController player;

    private void Start()
    {
        sstate = sp_anim.AnimationState;
        InputController.ins.paused = false;
        StartIdle();
    }

    // Update is called once per frame
    void Update()
    {
        if (InputController.ins.paused) return;

        CheckInput();
        HandleJump();

        CheckDash();

        HandleAttack();

        if (stateComplete)
        {
            SelectState();
        }
        UpdateState();
    }

    void FixedUpdate()
    {
        if (InputController.ins.paused) return;

        CheckGround();
        //CheckKneel();

        HandleXMovement();
        ApplyFriction();
    }


    void SelectState()
    {
        //stateComplete = false;

        //if (Input.GetKeyDown(KeyCode.X))
        //{
        //    timeAttack = 1;
        //    state = PlayerStates.attack;
        //    StartAttack();
        //    stateComplete = false;
        //}
        //else
        //{
        stateComplete = false;
        if (grounded)
        {
            if (isDash)
            {
                state = PlayerStates.dash;
                StartDash();
            }
            else if (isAttack)
            {
                state = PlayerStates.attack;
                StartAttack();
            }
            else
            {
                if (xInput == 0f)
                {
                    state = PlayerStates.idle;
                    StartIdle();
                }
                else
                {
                    state = PlayerStates.run;
                    StartRunning();
                }
                    
            }
        }
        else
        {
            if (isDash)
            {
                state = PlayerStates.dash;
                StartDash();
            }
            else
            {
                state = PlayerStates.air;
                StartAirborn();
            }
        }
        //}
    }

    void UpdateState()
    {
        switch (state)
        {
            case PlayerStates.idle:
                UpdateIdle();
                break;
            case PlayerStates.dash:
                UpdateDash();
                break;
            case PlayerStates.run:
                UpdateRun();
                break;
            case PlayerStates.air:
                UpdateAirborn();
                break;
            case PlayerStates.attack:
                UpdateAttack();
                break;
        }
    }
    void StartDash()
    {
        sstate.SetAnimation(0, "dash", true);
    }
    void StartIdle()
    {
        sstate.SetAnimation(0, "idle", true);
    }
    void StartRunning()
    {
        sstate.SetAnimation(0, "run", true);
    }
    void StartAirborn()
    {
        sstate.SetAnimation(0, "jump2", true);
    }

    void StartAttack()
    {
        sstate.SetAnimation(0, "attack", false);
    }

    void UpdateIdle()
    {
        if (!grounded || xInput != 0f || isDash || isAttack)
        {
            stateComplete = true;
        }
    }

    void UpdateRun()
    {
        if (!grounded || xInput == 0f || isAttack || isDash)
        {
            stateComplete = true;
        }
    }

    void UpdateAirborn()
    {
        if (grounded || isDash)
        {
            stateComplete = true;
        }
    }

    void UpdateAttack()
    {
        if(timeAttack < 0)
        {
            stateComplete = true;
            isAttack = false;
            //state = PlayerStates.idle;
            //StartIdle();
        }
        else
        {
            timeAttack -= Time.deltaTime;
        }

        if(timeAttack2 < 0)
        {
            //player.Attack();
        }
        else
        {
            timeAttack2 -= Time.deltaTime;
        }
        //StartCoroutine(AttackDelay());
    }

    void UpdateDash()
    {
        //if (!isDash || !grounded || xInput != 0)
        //{
        //    stateComplete = true;
        //}

        if(timeDash < 0)
        {
            stateComplete = true;
            isDash = false;
        }
        else
        {
            timeDash -= Time.deltaTime;
        }
    }

    void CheckInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");
        Debug.Log("x inoput: " + xInput);
        yInput = Input.GetAxis("Vertical");
    }

    void HandleXMovement()
    {
        if (Mathf.Abs(xInput) > 0 )
        {
            if (!isDash)
            {

                //increment velocity by our accelleration, then clamp within max
                float increment = xInput * acceleration;
                float newSpeed = Mathf.Clamp(body.velocity.x + increment, -maxXSpeed, maxXSpeed);
                body.velocity = new Vector2(newSpeed, body.velocity.y);
            }
            else
            {
                float newSpeed = dashSpeed * transform.localScale.x;
                body.velocity = new Vector2(newSpeed, body.velocity.y);
            }
            FaceInput();
        }
    }

    void FaceInput()
    {
        float direction = Mathf.Sign(xInput);
        transform.localScale = new Vector3(direction, 1, 1);
    }

    void HandleJump()
    {
        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) && grounded)
        {
            body.velocity = new Vector2(body.velocity.x, jumpSpeed);
        }
    }

    void HandleAttack()
    {
        if ((Input.GetKeyDown(KeyCode.X) || Input.GetMouseButtonDown(0)) && !isAttack)
        {
            isAttack = true;
            timeAttack = 0.6f;
            if (timeAttack2 <= 0)
            {
                timeAttack2 = 1f;

                player.Attack();
            }
        }
    }

    void HandleDash()
    {

    }

    IEnumerator AttackDelay()
    {
        yield return new WaitForSeconds(1f);
        stateComplete = true;

    }

    void CheckGround()
    {
        grounded = Physics2D.OverlapAreaAll(groundCheck.bounds.min, groundCheck.bounds.max, groundMask).Length > 0;
    }

    void CheckDash()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            isDash = true;
            timeDash = 0.5f;
        }
    }

    void ApplyFriction()
    {
        if (!isDash)
        {
            if (grounded && xInput == 0 && body.velocity.y <= 0)
            {
                body.velocity *= groundDecay;
            }
        }
        else
        {
            float dir = transform.localScale.x; // 1 hoặc -1
            body.velocity = new Vector2(dir * dashSpeed, body.velocity.y);
        }
    }

}
