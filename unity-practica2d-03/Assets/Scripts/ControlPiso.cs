using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlPiso : MonoBehaviour
{
    private float speedPiso = 8f;
    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * speedPiso * Time.deltaTime);
    }
}
