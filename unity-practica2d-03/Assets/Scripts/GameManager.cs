using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // 4 referencias
    public static GameManager Instance { get; private set; }
    [SerializeField] private GameObject PantallaGameOver;
    // Mensaje de Unity | 0 referencias
    private void Awake()
    {
        
    }

    // 1 referencia
    public void ActivarPantallaGameOver()
    {
        
    }

    // 0 referencias
    public void ReiniciarScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    // Mensaje de Unity | 0 referencias
    void Update()
    {
        
    }
}