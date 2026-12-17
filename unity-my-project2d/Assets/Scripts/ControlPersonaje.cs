using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlPersonaje : MonoBehaviour
{
    private float speed;
    private Rigidbody2D personajeRB;
    private Vector2 moveActual;
    private Animator personajeAnimator;

    // Variables para el salto
    [SerializeField] private float fuerzaSalto = 8f; // Fuerza del salto
    [SerializeField] private LayerMask capaSuelo;    // Capa del suelo
    [SerializeField] private Transform detectorSuelo; // Objeto para detectar suelo
    private bool enSuelo = true;                     // ¿Está en el suelo?
    private float radioDeteccion = 0.2f;             // Radio de detección

    void Start()
    {
        speed = 3f;
        personajeRB = GetComponent<Rigidbody2D>();
        personajeAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        // Movimiento horizontal/vertical
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        moveActual = new Vector2(moveX, moveY).normalized;

        // Detección del suelo
        enSuelo = Physics2D.OverlapCircle(detectorSuelo.position, radioDeteccion, capaSuelo);

        // Salto (usando la tecla Space)
        if (Input.GetButtonDown("Jump") && enSuelo)
        {
            personajeRB.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
            personajeAnimator.SetBool("Jump", true); 
        }
        else
        {
            personajeAnimator.SetBool("Jump", false); 
        }

        // Actualizar parámetros del Animator
        personajeAnimator.SetFloat("Horizontal", moveX);
        personajeAnimator.SetFloat("Vertical", moveY);
        personajeAnimator.SetFloat("Speed", moveActual.sqrMagnitude);
    }

    void FixedUpdate()
    {
        // Movimiento horizontal
        personajeRB.MovePosition(personajeRB.position + (moveActual * speed * Time.fixedDeltaTime));
    }

    // Dibuja el radio de detección (opcional, para debug)
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(detectorSuelo.position, radioDeteccion);
    }
}




