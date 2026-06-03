using UnityEngine;

public class MusicaFondo : MonoBehaviour
{
    private static MusicaFondo instancia;

    void Awake()
    {
        // Si ya existe una instancia destruir esta
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
    }
}