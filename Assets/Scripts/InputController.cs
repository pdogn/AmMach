using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputController : MonoBehaviour
{
    public static InputController ins;
    [SerializeField] private ETCButton btnAttack;
    [SerializeField] private PlayerController player;
    public bool paused = false;

    public bool isRun;

    private void Awake()
    {
        if(ins == null)
        {
            ins = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        //if (!paused)
        //{
        //    float x = ETCInput.GetAxis("Horizontal");

        //    if (x != 0)
        //    {
        //        isRun = true;
        //        player.Run(x < 0);
        //    }
        //    else
        //    {
        //        isRun = false;
        //        player.Idle();
        //    }

        //    if (Input.GetKeyDown(KeyCode.X) || Input.GetMouseButtonDown(0))
        //    {
        //        player.Attack();
        //    }

        //    if (Input.GetKeyDown(KeyCode.UpArrow))
        //    {
        //        player.Jump();
        //    }

        //    if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        //    {
        //        player.Dash();
        //    }
        //}
    }
}
