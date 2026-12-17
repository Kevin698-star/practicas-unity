using UnityEngine;
using UnityEngine.SceneManagement;

public class FrutasManager : MonoBehaviour
{
    public void todaslasfrutas()
    {
        int frutasActivas = 0;
        foreach (Transform fruta in transform)
        {
            if (fruta.gameObject.activeSelf)
            {
                frutasActivas++;
            }
        }
        if (frutasActivas == 1)
        {
            Debug.Log("No quedan frutas, ¡Victoria!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void ReiniciarFrutas()
    {
        foreach (Transform fruta in transform)
        {
            fruta.gameObject.SetActive(true);
            SpriteRenderer sr = fruta.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = true;
            if (fruta.childCount > 0)
                fruta.GetChild(0).gameObject.SetActive(false);
        }

        
    }
}