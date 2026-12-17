using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlDisparo : MonoBehaviour
{
    public int valor = 1;
    public int valor2 = 1;
    public int valor3= 1;
    public int porcentaje;
    
    public static int enemigosDestruidos = 0;
   
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(10 * Time.deltaTime, 0, 0);
        if (transform.position.x > 12) Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "enemigo")
        
       {
            GameManager.Instance.SumarPuntos(valor);
            Destroy(gameObject);
            Destroy(collision.gameObject);
            
            ControlNave.enemigosDestruidos++;
        }
        if (collision.tag == "enemigo2")

        {
            GameManager.Instance.SumarPuntos(valor2);
            Destroy(gameObject);
            Destroy(collision.gameObject);
          
            ControlNave.enemigosDestruidos++;
        }
        if (collision.tag == "enemigo3")

        {
            GameManager.Instance.SumarPuntos(valor3);
            Destroy(gameObject);
            Destroy(collision.gameObject);
           
            ControlNave.enemigosDestruidos++;
        }
    }
}
