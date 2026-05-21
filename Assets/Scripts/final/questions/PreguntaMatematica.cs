using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class PreguntaMatematica : MonoBehaviour
{
    [Header("UI")]
    public GameObject panelPregunta;
    public TextMeshProUGUI textoPregunta;
    public TextMeshProUGUI textoIntentos;
    public TextMeshProUGUI textoFeedback;
    public TMP_InputField inputRespuesta;

    [Header("Configuracion")]
    public string siguienteNivel = "Lvl2";
    public int intentosMaximos = 3;

    public enum TipoOperacion { Suma, Resta, Multiplicacion, Division, Todas }
    public TipoOperacion tipoOperacion = TipoOperacion.Todas;

    private int respuestaCorrecta;
    private int intentosRestantes;
    private bool panelAbierto = false;

    void Start()
    {
        panelPregunta.SetActive(false);
        intentosRestantes = intentosMaximos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !panelAbierto)
        {
            AbrirPanel();
        }
    }

    void PausarEnemigos(bool pausar)
    {
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemigo in enemigos)
        {
            EnemyController2 ec2 = enemigo.GetComponent<EnemyController2>();
            if (ec2 != null) ec2.enabled = !pausar;

            EnemyController ec = enemigo.GetComponent<EnemyController>();
            if (ec != null) ec.enabled = !pausar;

            Rigidbody2D rb = enemigo.GetComponent<Rigidbody2D>();
            if (rb != null && pausar)
                rb.linearVelocity = Vector2.zero;
        }
    }

    void AbrirPanel()
    {
        panelAbierto = true;
        panelPregunta.SetActive(true);
        intentosRestantes = intentosMaximos;
        GenerarPregunta();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.GetComponent<playerController>().enabled = false;
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }

        PausarEnemigos(true);

        inputRespuesta.text = "";
        StartCoroutine(ActivarInput());
    }

    IEnumerator ActivarInput()
    {
        yield return new WaitForSeconds(0.2f);
        EventSystem.current.SetSelectedGameObject(null);
        yield return new WaitForSeconds(0.1f);
        EventSystem.current.SetSelectedGameObject(inputRespuesta.gameObject);
        inputRespuesta.ActivateInputField();
        inputRespuesta.Select();
    }

    void GenerarPregunta()
    {
        int operacion;

        if (tipoOperacion == TipoOperacion.Suma)
            operacion = 0;
        else if (tipoOperacion == TipoOperacion.Resta)
            operacion = 1;
        else if (tipoOperacion == TipoOperacion.Multiplicacion)
            operacion = 2;
        else if (tipoOperacion == TipoOperacion.Division)
            operacion = 3;
        else
            operacion = Random.Range(0, 4);

        switch (operacion)
        {
            case 0: // Suma
                int a0 = Random.Range(1, 20);
                int b0 = Random.Range(1, 20);
                textoPregunta.text = $"¿Cuánto es {a0} + {b0}?";
                respuestaCorrecta = a0 + b0;
                break;

            case 1: // Resta
                int a1 = Random.Range(1, 20);
                int b1 = Random.Range(1, 20);
                if (a1 < b1) { int temp = a1; a1 = b1; b1 = temp; }
                textoPregunta.text = $"¿Cuánto es {a1} - {b1}?";
                respuestaCorrecta = a1 - b1;
                break;

            case 2: // Multiplicacion
                int a2 = Random.Range(1, 12);
                int b2 = Random.Range(1, 12);
                textoPregunta.text = $"¿Cuánto es {a2} x {b2}?";
                respuestaCorrecta = a2 * b2;
                break;

            case 3: // Division
                int b3 = Random.Range(1, 10);
                int resultado = Random.Range(1, 10);
                int a3 = b3 * resultado; // asegurar division exacta
                textoPregunta.text = $"¿Cuánto es {a3} ÷ {b3}?";
                respuestaCorrecta = resultado;
                break;
        }

        textoIntentos.text = $"Intentos: {intentosRestantes}/{intentosMaximos}";
        textoFeedback.text = "";
    }

    void ReactivarJugador()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            player.GetComponent<playerController>().enabled = true;

        PausarEnemigos(false);
    }

    public void VerificarRespuesta()
    {
        if (int.TryParse(inputRespuesta.text, out int respuesta))
        {
            if (respuesta == respuestaCorrecta)
            {
                textoFeedback.text = "¡Correcto! Avanzando...";
                ReactivarJugador();
                Invoke("CargarSiguienteNivel", 1f);
            }
            else
            {
                intentosRestantes--;
                textoIntentos.text = $"Intentos: {intentosRestantes}/{intentosMaximos}";

                if (intentosRestantes <= 0)
                {
                    textoFeedback.text = "¡Sin intentos! Reiniciando...";
                    ReactivarJugador();
                    Invoke("ReiniciarJuego", 1.5f);
                }
                else
                {
                    textoFeedback.text = $"Incorrecto. Te quedan {intentosRestantes} intentos.";
                    inputRespuesta.text = "";
                    StartCoroutine(ActivarInput());
                }
            }
        }
        else
        {
            textoFeedback.text = "Escribe un número válido.";
        }
    }

    void CargarSiguienteNivel()
    {
        string escenaActual = SceneManager.GetActiveScene().name;

        if (escenaActual == "nivel1") ProgresoJuego.DesbloquearSiguienteNivel(2);
        else if (escenaActual == "Lvl1") ProgresoJuego.DesbloquearSiguienteNivel(3);
        else if (escenaActual == "lvl2") ProgresoJuego.DesbloquearSiguienteNivel(4);
        else if (escenaActual == "Lvl3") ProgresoJuego.DesbloquearSiguienteNivel(5);

        SceneManager.LoadScene(siguienteNivel);
    }
    /// <summary>
    /// ////////////////////
    /// </summary>
    void ReiniciarJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}