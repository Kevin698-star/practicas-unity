using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class HUD : MonoBehaviour
{
    public TextMeshProUGUI txt;
    public TextMeshProUGUI txt2;
    public TextMeshProUGUI txt3;
    public TextMeshProUGUI txt4;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        txt.text = GameManager.Instance.puntosTotalesGlovales.ToString();
        txt2.text = GameManager.Instance.vidas.ToString();
        txt3.text = ControlNave.balasDisparadas.ToString();
        txt4.text = "Precisión: " + ControlNave.CalcularPorcentaje().ToString("F2") + "%";

    }
}
