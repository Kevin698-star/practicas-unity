using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreadorEnemigos : MonoBehaviour
{
    public GameObject prefabEnemigo;
    private float tiempoInicial = 2f;
    private float tiempoEspera = 0.8f;
    void Start()
    {
        Invoke("CrearEnemigo", tiempoInicial);
    }

    private void CrearEnemigo()
    {
        GameObject enemy = Instantiate(prefabEnemigo);
        float positionY = Random.Range(-3f, 3f);
        enemy.transform.position = new Vector3(14, positionY, 0);
        Invoke("CrearEnemigo", tiempoEspera);
    }
    void Update()
    {

    }
}
