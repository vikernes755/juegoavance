using UnityEngine;
using UnityEngine.SceneManagement;

public class PausaMenu : MonoBehaviour
{
    public GameObject panelPausa;
    private bool pausado = false;


    void Start()
    {
        panelPausa.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePausa();
    }

    public void TogglePausa()
    {
        pausado = !pausado;
        panelPausa.SetActive(pausado);
        Time.timeScale = pausado ? 0f : 1f;
    }

    public void Continuar()
    {
        pausado = false;
        panelPausa.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrMenuNiveles()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SelectLevel");
    }

    public void IrMenuInicial()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuInitial");
    }
}