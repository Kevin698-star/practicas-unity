using System.Collections.Generic;
using UnityEngine;

public class MensajesEducativos : MonoBehaviour
{
    public static MensajesEducativos instancia;

    public List<string> mensajesApple;
    public List<string> mensajesBanana;
    public List<string> mensajesKiwi;

    public List<string> mensajesPina;
    public List<string> mensajesMelon;
    public List<string> mensajesNaranja;

    private void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public string ObtenerMensaje(string tipo)
    {
        List<string> lista = null;

        switch (tipo)
        {
            case "Apple": lista = mensajesApple; break;
            case "Banana": lista = mensajesBanana; break;
            case "Kiwi": lista = mensajesKiwi; break;
            case "Pina": lista = mensajesPina; break;
            case "Melon": lista = mensajesMelon; break;
            case "Naranja": lista = mensajesNaranja; break;
        }

        if (lista != null && lista.Count > 0)
        {
            int index = Random.Range(0, lista.Count);
            string mensaje = lista[index];
            lista.RemoveAt(index); 
            return mensaje;
        }

        return "🍉 Fruta recolectada.";
    }

    public void ReiniciarMensajes()
    {
       
    }
}
