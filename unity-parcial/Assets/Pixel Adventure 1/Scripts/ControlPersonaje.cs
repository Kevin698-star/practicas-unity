using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlPersonaje : MonoBehaviour
{
    public float runSpeed =2;
    public float jumpSpeed = 3;
    Rigidbody2D rb2d;

    public bool activado = false;
    public float pocoLento = 0.5f;
    public float MuchoRapido = 1f;
    public SpriteRenderer sprite;
    public Animator animator;
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        if(Input.GetKey("d") || Input.GetKey("right"))
        {
            rb2d.velocity = new Vector2(runSpeed, rb2d.velocity.y);
            sprite.flipX = false;
            animator.SetBool("Run", true);

        }
        else if(Input.GetKey("a") || Input.GetKey("left"))
        {
            rb2d.velocity = new Vector2(-runSpeed, rb2d.velocity.y);
            sprite.flipX = true;
            animator.SetBool("Run", true);
        }
        else
        {
            rb2d.velocity = new Vector2(0, rb2d.velocity.y);
            animator.SetBool("Run", false);
        }
        if (Input.GetKey("space") && CheckPiso.tocasuelo)
        {
            rb2d.velocity = new Vector2(rb2d.velocity.x, jumpSpeed);
        }
        if (CheckPiso.tocasuelo == false)
        {
            animator.SetBool("jum", true);
            animator.SetBool("Run", false);
        }
        if (CheckPiso.tocasuelo == true)
        {
            animator.SetBool("jum", false);
            
        }
        if (activado)
        {
            if (rb2d.velocity.y<0)
            {
                rb2d.velocity += Vector2.up * Physics2D.gravity.y * (pocoLento) * Time.deltaTime;
            }

            if (rb2d.velocity.y > 0 && !Input.GetKey("space"))
            {
                rb2d.velocity += Vector2.up * Physics2D.gravity.y * (MuchoRapido) * Time.deltaTime;
            }
        }
    }
}
