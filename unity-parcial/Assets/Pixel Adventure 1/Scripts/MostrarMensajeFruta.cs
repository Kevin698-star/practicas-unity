using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MostrarMensajeFruta : MonoBehaviour
{
    public GameObject panelMensaje;
    public Text textoMensaje;
    public float duracion = 3f;

    public void Mostrar(string mensaje)
    {
        StopAllCoroutines();  // Evita superposición de mensajes
        StartCoroutine(MostrarYDesaparecer(mensaje));
    }

    IEnumerator MostrarYDesaparecer(string mensaje)
    {
        panelMensaje.SetActive(true);
        textoMensaje.text = mensaje;

        yield return new WaitForSeconds(duracion);

        panelMensaje.SetActive(false);
        textoMensaje.text = "";  // ✅ Limpia el texto al ocultar
    }
}
