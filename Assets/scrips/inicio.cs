using UnityEngine;
using UnityEngine.SceneManagement;

public class inicio : MonoBehaviour
{
    // Nombre exacto de la escena a cargar
    public string nivel1;

    public void CargarEscena()
    {
        SceneManager.LoadScene(nivel1);
    }
}

