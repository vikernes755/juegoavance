using UnityEngine;
using UnityEngine.UI;

public class PlayerRespawn : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 5;
    private int vidaActual;
    public Slider barraVida;

    [Header("Respawn")]
    private Vector3 puntoRespawn;
    private Animator animator;
    private bool muerto = false;

    void Start()
    {
        puntoRespawn = transform.position;
        animator = GetComponent<Animator>();
        vidaActual = vidaMaxima;

        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaMaxima;
        }
    }

    public void SetRespawn(Vector3 nuevoPunto)
    {
        puntoRespawn = nuevoPunto;
    }

    public void RecibirDanio()
    {
        if (muerto) return;

        vidaActual--;

        if (barraVida != null)
            barraVida.value = vidaActual;

        if (animator != null)
            animator.SetTrigger("hurt");

        // Cambiar <= 0 por <= -1
        if (vidaActual <= -1)
            Morir();
    }

    public void Morir()
    {
        if (muerto) return;
        muerto = true;

        if (animator != null)
            animator.SetTrigger("morir");

        Invoke("Respawn", 1f);
    }

    void Respawn()
    {
        muerto = false;
        vidaActual = vidaMaxima;
        transform.position = puntoRespawn;

        if (barraVida != null)
            barraVida.value = vidaMaxima;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        // Resetear animación
        if (animator != null)
        {
            animator.ResetTrigger("morir");
            animator.Play("idle");
        }
    }
}