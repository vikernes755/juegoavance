using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SistemaPuntos : MonoBehaviour
{
    public static SistemaPuntos instancia;
    public static int puntosTotales = 0;

    public TextMeshProUGUI textoPuntos;
    public int puntosPorEnemigo = 100;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        // Cargar puntos guardados
        puntosTotales = PlayerPrefs.GetInt("Puntos", 0);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneCargada;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneCargada;
    }

    void OnSceneCargada(Scene scene, LoadSceneMode mode)
    {
        GameObject textoObj = GameObject.Find("TextoPuntos");
        if (textoObj != null)
            textoPuntos = textoObj.GetComponent<TextMeshProUGUI>();

        ActualizarUI();
    }

    public void AgregarPuntos(int puntos)
    {
        puntosTotales += puntos;
        PlayerPrefs.SetInt("Puntos", puntosTotales);
        PlayerPrefs.Save();
        ActualizarUI();
    }

    public void ReiniciarPuntos()
    {
        puntosTotales = 0;
        PlayerPrefs.SetInt("Puntos", 0);
        PlayerPrefs.Save();
        ActualizarUI();
    }

    void ActualizarUI()
    {
        if (textoPuntos != null)
            textoPuntos.text = $"Puntos: {puntosTotales}";
    }
}