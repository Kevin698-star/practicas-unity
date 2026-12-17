using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlEnemigo3 : MonoBehaviour
{
    private float velocidadInicial = 4f;
    private float aceleracion = 7f;
    private float velocidadActual;

    void Start()
    {
        velocidadActual = velocidadInicial;
    }

    void Update()
    {
        // Aumenta progresivamente la velocidad
        velocidadActual += aceleracion * Time.deltaTime;

        // Movimiento hacia la izquierda con aceleración
        transform.Translate(-velocidadActual * Time.deltaTime, 0, 0);

        // Destruir cuando salga de la pantalla
        if (transform.position.x < -12)
        {
            Destroy(gameObject);
        }
    }
}
