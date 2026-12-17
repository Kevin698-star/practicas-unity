using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPiso : MonoBehaviour
{

    public static bool tocasuelo;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        tocasuelo = true;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        tocasuelo = false;
    }

}
