using UnityEngine;

public class camara : MonoBehaviour
{
    public Transform objetivo;
    public float suavizado = 5f;

    public float limiteIzquierdo = 0f; // borde del mapa
    public float limiteDerecho = 50f;  // opcional

    private float yFija;
    private float zFija;
    private float camHalfWidth;

    void Start()
    {
        yFija = transform.position.y;
        zFija = transform.position.z;

        Camera cam = GetComponent<Camera>();
        camHalfWidth = cam.orthographicSize * cam.aspect;

        // 🔥 Inicia pegada al límite izquierdo
        transform.position = new Vector3(
            limiteIzquierdo + camHalfWidth,
            yFija,
            zFija
        );
    }

    void LateUpdate()
    {
        if (objetivo == null) return;

        float targetX = Mathf.Clamp(
            objetivo.position.x,
            limiteIzquierdo + camHalfWidth,
            limiteDerecho - camHalfWidth
        );

        Vector3 posicionDeseada = new Vector3(targetX, yFija, zFija);

        transform.position = Vector3.Lerp(
            transform.position,
            posicionDeseada,
            suavizado * Time.deltaTime
        );
    }
}