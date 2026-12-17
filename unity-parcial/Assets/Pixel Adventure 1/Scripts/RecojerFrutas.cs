using UnityEngine;

public class RecojerFrutas : MonoBehaviour
{
    public string tipoFruta; // Apple, Banana, Kiwi, Pina, Melon, Naranja

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GetComponent<SpriteRenderer>().enabled = false;
            transform.GetChild(0).gameObject.SetActive(true);

            string mensaje = MensajesEducativos.instancia.ObtenerMensaje(tipoFruta);
            FindObjectOfType<MostrarMensajeFruta>().Mostrar(mensaje);

            FindObjectOfType<FrutasManager>().todaslasfrutas();
            Invoke("DesactivarFruta", 0.5f);
        }
    }

    void DesactivarFruta()
    {
        gameObject.SetActive(false);
    }
}
