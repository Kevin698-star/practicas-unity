using UnityEngine;
using UnityEngine.UI;

public class ControlMusica : MonoBehaviour
{
    public AudioSource musica;
    public Text textoBoton;

    private static ControlMusica instancia;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject); // El GameObject que tenga este script no se destruye
        }
        else
        {
            Destroy(gameObject); // Evita duplicados
        }
    }

    public void ToggleMusica()
    {
        musica.mute = !musica.mute;
        textoBoton.text = musica.mute ? "Música: OFF" : "Música: ON";
    }
}
