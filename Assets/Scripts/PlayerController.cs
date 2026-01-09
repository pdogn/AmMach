using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed;
    //public Animator anim;
    private int hp;
    private int mana;

    Vector3 startPos;

    private bool isRun = false;
    private bool isLeft = false;
    bool running;
    bool idling;
    bool dashing;

    private bool inGround = true;
    private bool inGround2 = true;

    public BoxCollider2D attackCol;

    [HideInInspector] public bool isAttack = false;

    public SkeletonAnimation sp_anim;
    private Spine.AnimationState state;

    void Start()
    {
        startPos = transform.position;

        state = sp_anim.AnimationState;

        //PlayIdle();
        //state.SetAnimation(0, "dash", true);
    }

    public void Run(bool left)
    {
        isLeft = left;
        isRun = true;
        dashing = false;
        if (!running && inGround2 && !dashing)
        {
            idling = false;
            running = true;
            PlayRun();
        }
        //anim.SetBool("run", true);
        //anim.SetBool("idle", false);
    }

    public void Jump()
    {
        if (inGround)
        {
            running = false;
            idling = false;
            PlayJump();
            isRun = true;
            //anim.Play("Jump");
            inGround = false;
            inGround2 = false;
            GetComponent<Rigidbody2D>().AddForce(new Vector2(0, 1) * 300);
            StartCoroutine(InGroundCoroutine());
        }
    }

    public void Dash()
    {
        if (inGround && !dashing)
        {
            dashing = true;
            PlayDash();
        }
    }

    IEnumerator InGroundCoroutine()
    {
        yield return new WaitForSeconds(2);
        inGround = true;
        //PlayIdle();
    }

    IEnumerator AttackCoroutine()
    {
        yield return new WaitForSeconds(0.25f);
        attackCol.enabled = true;
        yield return new WaitForSeconds(0.5f);
        attackCol.enabled = false;
        yield return new WaitForSeconds(0.25f);
        isAttack = false;
    }

    public void Idle()
    {
        //PlayIdle();
        //anim.SetBool("idle", true);
        //anim.SetBool("run", false);
        isRun = false;
        if (!idling && inGround && !dashing)
        {
            idling = true;
            running = false;
            dashing = false;
            PlayIdle();
        }
    }

    public void Attack()
    {
        //PlayAttack();
        //anim.Play("Attack");
        isRun = false;
        isAttack = true;
        StartCoroutine(AttackCoroutine());
    }

    private void Update()
    {
        if (isRun && !isAttack)
        {
            if (isLeft)
            {
                transform.position += Vector3.left * speed * Time.deltaTime;
                transform.localScale = new Vector3(-1, 1, 1);
            }
            else
            {
                transform.position += Vector3.right * speed * Time.deltaTime;
                transform.localScale = new Vector3(1, 1, 1);
            }
        }
    }

    public void PlayIdle()
    {
        state.SetAnimation(0, "idle", true);
    }

    public void PlayRun()
    {
        state.SetAnimation(0, "run", true);
    }

    public void PlayAttack()
    {
        state.SetAnimation(0, "attack", false);
        state.AddAnimation(0, "idle", true, 0);
    }

    public void PlayJump()
    {
        state.SetAnimation(0, "jump2", true);
        StartCoroutine(JumpToIdle());
    }

    public void PlayDash()
    {
        state.SetAnimation(0, "dash", false);
        state.AddAnimation(0, "idle", true, 0);
    }

    IEnumerator JumpToIdle()
    {
        yield return new WaitForSeconds(1);
        state.SetAnimation(0, "idle", true);
        inGround2 = true;
        if (InputController.ins.isRun)
        {
            PlayRun();
        }
        else
        {
            state.SetAnimation(0, "idle", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("reStart"))
        {
            SetStartPosition();
        }
    }

    void SetStartPosition()
    {
        transform.position = startPos;
    }
}
