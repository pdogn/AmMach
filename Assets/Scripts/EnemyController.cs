using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public int hp = 3;

    public Animator anim;

    bool isHurt;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "attack")
        {
            if (!isHurt)
            {
                isHurt = true;

                anim.SetTrigger("Hurt");
                hp -= 1;

                CameraShake.ins.Shake(0.2f, 0.1f);

                if (hp < 0)
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "attack")
        {
            if (isHurt)
            {
                isHurt = false;
            }
        }
    }
}
