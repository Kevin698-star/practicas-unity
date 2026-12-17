using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicio : MonoBehaviour
{
    public void IniciarJuego()
    {
        SceneManager.LoadScene("Nivel1"); 
    }
}