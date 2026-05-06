using UnityEngine;

public class plataforma : MonoBehaviour
{
    private Rigidbody2D rb;

    public float tiempoAntesDeCaer = 0.3f;
    private bool activado = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !activado)
        {
            bool vieneDesdeArriba = false;

            foreach (ContactPoint2D contacto in collision.contacts)
            {
                // Si el contacto es desde arriba, NO debe caer
                if (contacto.normal.y < -0.5f)
                {
                    vieneDesdeArriba = true;
                    break;
                }
            }

            // Si NO viene desde arriba → cae
            if (!vieneDesdeArriba)
            {
                activado = true;
                Invoke("Caer", tiempoAntesDeCaer);
            }
        }
    }

    void Caer()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
}