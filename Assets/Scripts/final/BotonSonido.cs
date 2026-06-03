using UnityEngine;
using UnityEngine.UI;

public class BotonSonido : MonoBehaviour
{
    private bool silenciado = false;
    private Image imagenBoton;

    // Color normal y difuminado
    public Color colorActivo = new Color(1f, 1f, 1f, 1f);
    public Color colorSilenciado = new Color(0.4f, 0.4f, 0.4f, 0.5f);

    void Start()
    {
        imagenBoton = GetComponent<Image>();
        silenciado = PlayerPrefs.GetInt("Silenciado", 0) == 1;
        AplicarEstado();
    }

    public void ToggleSonido()
    {
        silenciado = !silenciado;
        AplicarEstado();
        PlayerPrefs.SetInt("Silenciado", silenciado ? 1 : 0);
        PlayerPrefs.Save();
    }

    void AplicarEstado()
    {
        AudioListener.volume = silenciado ? 0f : 1f;

        if (imagenBoton != null)
            imagenBoton.color = silenciado ? colorSilenciado : colorActivo;
    }
}