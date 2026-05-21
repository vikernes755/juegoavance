using UnityEngine;

public class BarraVidaFija : MonoBehaviour
{
    private Transform enemigo;
    public float tiempoVisible = 2f; // segundos que permanece visible
    private float timer = 0f;

    void Start()
    {
        enemigo = transform.parent;
        // Ocultar al inicio
        gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        // Mantener escala positiva
        transform.localScale = new Vector3(
            Mathf.Abs(transform.localScale.x),
            Mathf.Abs(transform.localScale.y),
            Mathf.Abs(transform.localScale.z)
        );

        // Ocultar después del tiempo visible
        if (gameObject.activeSelf)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
                gameObject.SetActive(false);
        }
    }


    public void Mostrar()
    {
        gameObject.SetActive(true);
        timer = tiempoVisible;
    }
}