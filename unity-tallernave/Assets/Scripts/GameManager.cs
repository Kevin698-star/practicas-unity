using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private int puntosTotalesLocales;
    public int puntosTotalesGlovales { get { return puntosTotalesLocales; } }
    public int vidas = 3;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Debug.Log("Existe más de un Manager en Escena");
    }

    public void SumarPuntos(int puntosASumar)
    {
        puntosTotalesLocales += puntosASumar;
        Debug.Log("Puntos: " + puntosTotalesLocales);
    }

    public void PerderVida()
    {
        vidas--;
        Debug.Log("Vidas restantes: " + vidas);

        if (vidas <= 0)
        {
            Debug.Log("Game Over");
            
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Vidas iniciales: " + vidas);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
