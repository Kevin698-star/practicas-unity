using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ControlNave : MonoBehaviour
{
    public GameObject prefabBala;
    public static int balasDisparadas = 0;
    public static int enemigosDestruidos = 0;
    public static float CalcularPorcentaje()
    {
        return balasDisparadas > 0 ? (enemigosDestruidos / (float)balasDisparadas) * 100 : 0;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        procesarMovimiento();
        procesarDisparo();
    }
    public void procesarDisparo()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            GameObject Bala = Instantiate(prefabBala);
            Bala.transform.position = transform.position;
            balasDisparadas++;
        }
    }

    private void procesarMovimiento()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        if (horizontal > 0 && transform.position.x<11)
            transform.Translate(5 * Time.deltaTime, 0, 0);
        if (horizontal < 0 && transform.position.x >-11)
            transform.Translate(-5 * Time.deltaTime, 0, 0);
  
        if (vertical > 0 && transform.position.y < 4)
            transform.Translate(0, 5 * Time.deltaTime, 0);
        if (vertical < 0 && transform.position.y > -4)
            transform.Translate(0,-5 * Time.deltaTime, 0);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "enemigo")
        {
             Destroy(collision.gameObject);
            transform.position = Vector3.zero;

        }
        if (collision.tag == "enemigo2")
        {
            Destroy(collision.gameObject);
            transform.position = Vector3.zero;

        }
        if (collision.tag == "enemigo3")
        {
            Destroy(collision.gameObject);
            transform.position = Vector3.zero;

        }
        if (collision.CompareTag("enemigo") || collision.CompareTag("enemigo2") || collision.CompareTag("enemigo3"))
        {
            
            GameManager.Instance.PerderVida();
            Destroy(collision.gameObject);
            transform.position = Vector3.zero;
        }

    }

}
