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
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
            puntosTotales = PlayerPrefs.GetInt("Puntos", 0);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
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
        // Buscar el TextoPuntos en la nueva escena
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