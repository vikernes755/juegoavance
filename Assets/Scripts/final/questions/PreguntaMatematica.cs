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
    public GameObject iconoPregunta;

    [Header("Configuracion")]
    public string siguienteNivel = "Lvl2";
    public int intentosMaximos = 3;
    public int numeroPuerta = 1;

    public enum TipoOperacion { Suma, Resta, Multiplicacion, Division, Todas }
    public TipoOperacion tipoOperacion = TipoOperacion.Todas;

    public static int preguntasCorrectas = 0;
    public static int totalPuertas = 3;

    private int respuestaCorrecta;
    private int intentosRestantes;
    private bool panelAbierto = false;
    private bool yaContestada = false;

    private static PreguntaMatematica puertaActiva = null;

    void Start()
    {
        if (numeroPuerta == 1)
            preguntasCorrectas = 0;

        panelPregunta.SetActive(false);
        intentosRestantes = intentosMaximos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !panelAbierto && !yaContestada)
            AbrirPanel();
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

            Animator anim = enemigo.GetComponent<Animator>();
            if (anim != null) anim.speed = pausar ? 0f : 1f;

            Rigidbody2D rb = enemigo.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                if (pausar)
                {
                    rb.linearVelocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                    rb.constraints = RigidbodyConstraints2D.FreezeAll;
                    rb.bodyType = RigidbodyType2D.Static;
                }
                else
                {
                    rb.bodyType = RigidbodyType2D.Dynamic;
                    rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                }
            }
        }
    }

    void AbrirPanel()
    {
        puertaActiva = this;
        panelAbierto = true;
        panelPregunta.SetActive(true);
        intentosRestantes = intentosMaximos;
        GenerarPregunta();

        // Ocultar icono de pregunta
        if (iconoPregunta != null)
            iconoPregunta.SetActive(false);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerController pc = player.GetComponent<playerController>();
            if (pc != null) pc.enabled = false;

            Animator anim = player.GetComponent<Animator>();
            if (anim != null) anim.speed = 0f;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
                rb.bodyType = RigidbodyType2D.Static;
            }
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

        int a = 0, b = 0;

        switch (operacion)
        {
            case 0:
                a = Random.Range(2, 20);
                b = Random.Range(2, 20);
                respuestaCorrecta = a + b;
                textoPregunta.text = $"Puerta {numeroPuerta}/3\n¿Cuánto es {a} + {b}?";
                break;
            case 1:
                a = Random.Range(5, 20);
                b = Random.Range(1, a);
                respuestaCorrecta = a - b;
                textoPregunta.text = $"Puerta {numeroPuerta}/3\n¿Cuánto es {a} - {b}?";
                break;
            case 2:
                a = Random.Range(2, 12);
                b = Random.Range(2, 12);
                respuestaCorrecta = a * b;
                textoPregunta.text = $"Puerta {numeroPuerta}/3\n¿Cuánto es {a} x {b}?";
                break;
            case 3:
                b = Random.Range(2, 10);
                respuestaCorrecta = Random.Range(2, 10);
                a = b * respuestaCorrecta;
                textoPregunta.text = $"Puerta {numeroPuerta}/3\n¿Cuánto es {a} ÷ {b}?";
                break;
        }

        Debug.Log($"Puerta {numeroPuerta} — Respuesta correcta: {respuestaCorrecta}");

        textoIntentos.text = $"Intentos: {intentosRestantes}/{intentosMaximos}";
        textoFeedback.text = $"Correctas: {preguntasCorrectas}/{totalPuertas}";
    }

    void ReactivarJugador()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                rb.linearVelocity = Vector2.zero;
            }

            Animator anim = player.GetComponent<Animator>();
            if (anim != null) anim.speed = 1f;

            playerController pc = player.GetComponent<playerController>();
            if (pc != null) pc.enabled = true;
        }

        PausarEnemigos(false);
    }

    public void VerificarRespuesta()
    {
        if (puertaActiva == null) puertaActiva = this;

        if (int.TryParse(inputRespuesta.text, out int respuesta))
        {
            Debug.Log($"Jugador respondió: {respuesta} — Correcta: {puertaActiva.respuestaCorrecta}");

            if (respuesta == puertaActiva.respuestaCorrecta)
            {
                preguntasCorrectas++;
                puertaActiva.yaContestada = true;
                puertaActiva.panelAbierto = false;

                if (preguntasCorrectas >= totalPuertas)
                {
                    textoFeedback.text = "¡Nivel completado! Avanzando...";
                    ReactivarJugador();
                    panelPregunta.SetActive(false);
                    Invoke("CargarSiguienteNivel", 0.5f);
                }
                else
                {
                    textoFeedback.text = $"¡Correcto! Te quedan {totalPuertas - preguntasCorrectas} puertas más.";
                    ReactivarJugador();
                    Invoke("CerrarPanel", 0.8f);
                }
            }
            else
            {
                puertaActiva.intentosRestantes--;
                textoIntentos.text = $"Intentos: {puertaActiva.intentosRestantes}/{intentosMaximos}";

                if (puertaActiva.intentosRestantes <= 0)
                {
                    textoFeedback.text = "¡Sin intentos! Reiniciando...";
                    ReactivarJugador();
                    Invoke("ReiniciarJuego", 0.8f);
                }
                else
                {
                    textoFeedback.text = $"Incorrecto. Te quedan {puertaActiva.intentosRestantes} intentos.";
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

    void CerrarPanel()
    {
        panelPregunta.SetActive(false);
        puertaActiva = null;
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

    void ReiniciarJuego()
    {
        preguntasCorrectas = 0;
        puertaActiva = null;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}