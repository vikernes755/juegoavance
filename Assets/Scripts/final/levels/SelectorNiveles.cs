using UnityEngine;
using UnityEngine.UI;

public class SelectorNiveles : MonoBehaviour
{
    [Header("Botones de niveles")]
    public Button[] botonesNiveles;

    [Header("Candados")]
    public GameObject[] candados;

    void Start()
    {
        ProgresoJuego.CargarProgreso();
        ActualizarBotones();
    }

    void ActualizarBotones()
    {
        for (int i = 0; i < botonesNiveles.Length; i++)
        {
            bool desbloqueado = (i + 1) <= ProgresoJuego.nivelDesbloqueado;

            // Activar o desactivar botón
            botonesNiveles[i].interactable = desbloqueado;

            // Mostrar o esconder candado
            if (candados != null && i < candados.Length)
                candados[i].SetActive(!desbloqueado);
        }
    }
}