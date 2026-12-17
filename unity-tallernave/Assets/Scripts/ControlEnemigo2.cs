using UnityEngine;

public class ControlEnemigo2 : MonoBehaviour
{
    public float velocidadX = 5f;  // Velocidad hacia la izquierda
    public float velocidadY = 3f;  // Velocidad en el eje Y
    public float limiteSuperior = 4.5f;
    public float limiteInferior = -4.5f;

    private int direccionY = -1;  // Comienza moviéndose hacia abajo

    void Update()
    {
        // Movimiento hacia la izquierda
        transform.Translate(-velocidadX * Time.deltaTime, 0, 0);

        // Movimiento vertical con cambio de dirección en los límites
        transform.Translate(0, direccionY * velocidadY * Time.deltaTime, 0);

        // Cambia de dirección si alcanza los límites superior o inferior
        if (transform.position.y <= limiteInferior || transform.position.y >= limiteSuperior)
        {
            direccionY *= -1;  // Invierte la dirección
        }

        // Destruir el enemigo cuando salga por la izquierda
        if (transform.position.x < -12)
        {
            Destroy(gameObject);
        }
    }
}


