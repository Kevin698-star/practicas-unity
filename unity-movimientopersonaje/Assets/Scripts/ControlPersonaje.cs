using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlPersonaje : MonoBehaviour
{
    private float speed;
    private Rigidbody2D personajeRb;
    private Vector2 moveActual;
    private Vector2 lastDirection;
    private Animator personajeAnimator;
    [SerializeField] private KeyCode attackKey = KeyCode.Space;
    [SerializeField] private KeyCode rollKey = KeyCode.LeftShift; 
    private bool isRolling = false;
    private float rollCooldown = 0.5f; 
    private float lastRollTime = -1f;
    
    void Start()
    {
        speed = 3f;
        personajeRb = GetComponent<Rigidbody2D>();
        personajeAnimator = GetComponent<Animator>();
        lastDirection = new Vector2(0, -1); 
    }
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveActual = new Vector2(moveX, moveY).normalized;
        
        personajeAnimator.SetFloat("Horizontal", moveX);
        personajeAnimator.SetFloat("Vertical", moveY);
        personajeAnimator.SetFloat("Speed", moveActual.sqrMagnitude);
        if (moveActual.sqrMagnitude > 0)
        {
            lastDirection = moveActual;
        }
        if (Input.GetKeyDown(attackKey))
        {
            int attackDirection = GetAttackDirection(lastDirection);
            personajeAnimator.SetTrigger("Slash");
            personajeAnimator.SetInteger("AttackDirection", attackDirection);
        }
        
       
        if (!isRolling && Time.time > lastRollTime + rollCooldown)
        {
            
            if (Input.GetKey(rollKey))
            {
                
                if (Input.GetKey(KeyCode.UpArrow) && Input.GetKey(KeyCode.LeftArrow) && 
                    !Input.GetKey(KeyCode.RightArrow) && !Input.GetKey(KeyCode.DownArrow))
                {
                    StartRolling(7); 
                }
                
                else if (moveActual.sqrMagnitude > 0)
                {
                    
                    int rollDirection = GetAttackDirection(moveActual);
                    StartRolling(rollDirection);
                }
                else
                {
                    
                    int rollDirection = GetAttackDirection(lastDirection);
                    StartRolling(rollDirection);
                }
            }
        }
    }

    private void StartRolling(int direction)
    {
       
        isRolling = true;
        lastRollTime = Time.time;
        personajeAnimator.SetTrigger("Roll");
        personajeAnimator.SetInteger("RollDirection", direction);
        
       
    }

    private int GetAttackDirection(Vector2 direction)
    {
       
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360;
        
       
        if (angle >= 22.5f && angle < 67.5f) return 5; 
        if (angle >= 67.5f && angle < 112.5f) return 1; 
        if (angle >= 112.5f && angle < 157.5f) return 7; 
        if (angle >= 157.5f && angle < 202.5f) return 4; 
        if (angle >= 202.5f && angle < 247.5f) return 8; 
        if (angle >= 247.5f && angle < 292.5f) return 3; 
        if (angle >= 292.5f && angle < 337.5f) return 6; 
        return 2;
    }

    private void FixedUpdate()
    {
        personajeRb.MovePosition(personajeRb.position + (moveActual * speed * Time.fixedDeltaTime));
    }

   
    public void ResetRoll()
    {
        isRolling = false;
        personajeAnimator.ResetTrigger("Roll");
    }

    public void ResetAttack()
    {
        personajeAnimator.ResetTrigger("Slash");
    }
}