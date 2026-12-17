using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Estalactica : MonoBehaviour
{
    public Vector2 destino = new Vector2(-2.074f, -0.484f);
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            collision.gameObject.transform.position = destino;
            FindObjectOfType<FrutasManager>().ReiniciarFrutas();

        }
    }
}
