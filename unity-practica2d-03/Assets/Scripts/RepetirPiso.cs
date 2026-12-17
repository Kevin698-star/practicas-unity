using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepetirPiso : MonoBehaviour
{
    private float anchoPiso;
    // Start is called before the first frame update
    void Start()
    {
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        anchoPiso = boxCollider.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < -anchoPiso)
        {
            transform.Translate(Vector2.right * 2f * anchoPiso );
        }
    }
}
