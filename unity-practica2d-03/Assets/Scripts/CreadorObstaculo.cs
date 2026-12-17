using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreadorObstaculo : MonoBehaviour
{
    [SerializeField] private GameObject[] obstaculos;
    // Mensaje de Unity | 0 referencias
    void Start()
    {
        StartCoroutine(CreadorObstaculos());
    }
    // 1 referencia
    private IEnumerator CreadorObstaculos()
    {
        float minTime = 0.6f;
        float maxTime = 1.8f;
        while (true)
        {
            float crearEn = Random.Range(minTime, maxTime);
            int position = Random.Range(0, obstaculos.Length);
            Instantiate(obstaculos[position], transform.position, Quaternion.identity);
            yield return new WaitForSeconds(crearEn);
        }
    }
    // Mensaje de Unity | 0 referencias
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(collision.gameObject);
    }
}
