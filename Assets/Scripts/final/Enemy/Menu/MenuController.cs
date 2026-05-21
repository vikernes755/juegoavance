using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public GameObject botonReanudar;

    void Start()
    {
        ProgresoJuego.CargarProgreso();

        // Mostrar reanudar solo si ya jugó algún nivel
        if (botonReanudar != null)
            botonReanudar.SetActive(ProgresoJuego.nivelDesbloqueado > 1);
    }

    public void Play()
    {
        SceneManager.LoadScene("SelectLevel");


        SistemaPuntos.puntosTotales = 0;
        PlayerPrefs.SetInt("Puntos", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene("SelectLevel");

        if (SistemaPuntos.instancia != null)
            SistemaPuntos.instancia.ReiniciarPuntos();
        SceneManager.LoadScene("SelectLevel");
    }

    public void Continue()
    {
        string ultimoNivel = ProgresoJuego.ObtenerUltimoNivel();
        SceneManager.LoadScene(ultimoNivel);
    }

    public void Close()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
        Debug.Log("Saliendo del juego");
    }
}