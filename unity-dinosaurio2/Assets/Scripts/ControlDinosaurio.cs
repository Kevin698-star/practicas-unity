using UnityEngine;

public class ControlDinosaurio : MonoBehaviour
{
    private Rigidbody2D dinoRb;
    [SerializeField] private float fuerzaSalto;
    [SerializeField] private Transform checkPiso; // posicion del centro del circulo
    [SerializeField] private LayerMask layerPiso; // capa con la que debe hacer colision
    [SerializeField] private float radio; // radio del circulo para su tamaño

    // Start is called before the first frame update
    void Start()
    {
        dinoRb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            dinoRb.AddForce(Vector2.up * fuerzaSalto);
        }
        bool estaEnPiso = Physics2D.OverlapCircle(checkPiso.position, radio, layerPiso);
        if (Input.GetKeyDown(KeyCode.Space) && estaEnPiso)
        {
            dinoRb.AddForce(Vector2.up * fuerzaSalto);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(checkPiso.position, radio);
    }

}

