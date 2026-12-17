using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class Pregunta
{
    public string texto;
    public List<string> opciones;
    public int respuestaCorrecta;
}

public class ControlPrueba : MonoBehaviour
{
    public Text textoPregunta;
    public List<Button> botones;
    public List<Text> textosOpciones;
    public Text textoResultado;
    public GameObject panelResultado; 

    public List<Pregunta> preguntas;
    private int preguntaActual = 0;
    private int puntaje = 0;

    void Start()
    {
        if (textoResultado != null)
            textoResultado.gameObject.SetActive(false);

        MostrarPregunta();
    }

    void MostrarPregunta()
    {
        if (preguntaActual >= preguntas.Count)
        {
            TerminarPrueba();
            return;
        }

        Pregunta p = preguntas[preguntaActual];
        textoPregunta.text = p.texto;

        for (int i = 0; i < botones.Count; i++)
        {
            botones[i].interactable = true;
            textosOpciones[i].text = p.opciones[i];

            int iCapturado = i;
            botones[i].onClick.RemoveAllListeners();
            botones[i].onClick.AddListener(() => SeleccionarOpcion(iCapturado));
        }

        if (textoResultado != null)
            textoResultado.gameObject.SetActive(false);
    }

    void SeleccionarOpcion(int indice)
    {
        foreach (Button b in botones)
            b.interactable = false;

        if (textoResultado != null)
        {
            textoResultado.gameObject.SetActive(true);
            textoResultado.text = (indice == preguntas[preguntaActual].respuestaCorrecta)
                ? "✅ Correcto"
                : "❌ Incorrecto";
        }

        if (indice == preguntas[preguntaActual].respuestaCorrecta)
            puntaje++;

        preguntaActual++;
        StartCoroutine(EsperarYSiguiente());
    }

    IEnumerator EsperarYSiguiente()
    {
        yield return new WaitForSeconds(2f);
        MostrarPregunta();
    }

    void TerminarPrueba()
    {
        textoPregunta.text = "";
        foreach (var b in botones)
            b.gameObject.SetActive(false);

        if (textoResultado != null)
        {
            textoResultado.gameObject.SetActive(true);
            textoResultado.text = $"🎉 Prueba terminada\nPuntaje: {puntaje} / {preguntas.Count}";
        }

        StartCoroutine(EsperarYCambiarNivel());
    }

    IEnumerator EsperarYCambiarNivel()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
