using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlDinosaurio : MonoBehaviour
{
    private Rigidbody2D dinoRb;
    private Animator dinoAnimator;
    [SerializeField] private float fuerzaSalto;
    [SerializeField] private Transform CheckPiso;
    [SerializeField] private LayerMask LayerPiso;
    [SerializeField] private float radio;
    private bool estaEnPiso;
    private bool estaAgachado;

    // Start is called before the first frame update
    void Start()
    {
        dinoRb = GetComponent<Rigidbody2D>();
        dinoAnimator = GetComponent<Animator>();
        // Asegurarnos que empezamos en estado de correr
        estaAgachado = false;
        dinoAnimator.SetBool("EstaAgachado", false);
    }

    // Update is called once per frame
    void Update()
    {
        if (CheckPiso != null)
        {
            estaEnPiso = Physics2D.OverlapCircle(CheckPiso.position, radio, LayerPiso);
            
            // Modificamos la lógica para ser más explícita con el estado
            bool shouldCrouch = Input.GetKey(KeyCode.DownArrow) && estaEnPiso && !IsJumping();
            
            if (shouldCrouch != estaAgachado)
            {
                estaAgachado = shouldCrouch;
                dinoAnimator.SetBool("EstaAgachado", shouldCrouch);
            }

            if (Input.GetKeyDown(KeyCode.Space) && estaEnPiso && !estaAgachado)
            {
                dinoRb.AddForce(Vector2.up * fuerzaSalto);
            }

            dinoAnimator.SetBool("EstaEnPiso", estaEnPiso);
            Debug.Log($"EstaAgachado: {estaAgachado}");
        }
    }

    private bool IsJumping()
    {
        return !estaEnPiso || dinoRb.velocity.y > 0.1f;
    }

    private void OnDrawGizmos()
    {
        if (CheckPiso != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(CheckPiso.position, radio);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstáculo"))
        {
            dinoAnimator.SetTrigger("Muerto"); // Disparar la Animacion de Muerte
            GameManager.Instance.ActivarPantallaGameOver(); // Activar la Pantalla de Game Over
            Time.timeScale = 0f; // Detener el Juego
        }
    }
}