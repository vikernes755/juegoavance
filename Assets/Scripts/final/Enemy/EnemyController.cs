using UnityEngine;
using UnityEngine.UI;

public class EnemyController2 : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 3f;
    public float speedPersecucion = 5f;
    public LayerMask groundLayer;
    public float deteccionBorde = 0.5f;
    public float rangoDeteccion = 5f;

    private bool puedeMoverDerecha = true;
    private bool puedeMoverIzquierda = true;
    private bool moviendoDerecha = true;
    private bool persiguiendo = false;

    [Header("Vida")]
    public int vida = 7;
    public Slider barraVida;

    [Header("Ataque")]
    public float rangoAtaque = 1.2f;
    public float cooldownAtaque = 1f;
    public LayerMask playerLayer;

    private Transform player;
    private Animator animator;
    private Rigidbody2D rb;
    private bool muerto = false;
    private float timerAtaque = 0f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 1f;

        if (barraVida != null)
        {
            barraVida.maxValue = vida;
            barraVida.value = vida;
        }
    }

    void Update()
    {
        if (muerto || player == null) return;

        float distancia = Vector2.Distance(transform.position, player.position);
        timerAtaque += Time.deltaTime;

        persiguiendo = distancia <= rangoDeteccion;

        if (persiguiendo)
        {
            if (player.position.x > transform.position.x)
                transform.localScale = new Vector3(
                    -Mathf.Abs(transform.localScale.x),
                    transform.localScale.y,
                    transform.localScale.z);
            else
                transform.localScale = new Vector3(
                    Mathf.Abs(transform.localScale.x),
                    transform.localScale.y,
                    transform.localScale.z);
        }

        if (distancia <= rangoAtaque)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (animator != null)
                animator.SetFloat("speed", 0f);

            if (timerAtaque >= cooldownAtaque)
            {
                Atacar();
                timerAtaque = 0f;
            }
        }
        else if (persiguiendo)
        {
            Perseguir();
        }
        else
        {
            Patrullar();
        }
    }

    void Patrullar()
    {
        if (animator != null)
            animator.SetFloat("speed", 1f);

        Vector2 bordeDerecha = new Vector2(transform.position.x + deteccionBorde, transform.position.y);
        puedeMoverDerecha = Physics2D.Raycast(bordeDerecha, Vector2.down, 1f, groundLayer);

        Vector2 bordeIzquierda = new Vector2(transform.position.x - deteccionBorde, transform.position.y);
        puedeMoverIzquierda = Physics2D.Raycast(bordeIzquierda, Vector2.down, 1f, groundLayer);

        if (!puedeMoverDerecha) moviendoDerecha = false;
        if (!puedeMoverIzquierda) moviendoDerecha = true;

        if (moviendoDerecha && puedeMoverDerecha)
        {
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (!moviendoDerecha && puedeMoverIzquierda)
        {
            rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    void Perseguir()
    {
        if (animator != null)
            animator.SetFloat("speed", 1f);

        float direccionX = player.position.x - transform.position.x;

        // Mover horizontalmente — la gravedad maneja la caída automáticamente
        if (direccionX > 0)
            rb.linearVelocity = new Vector2(speedPersecucion, rb.linearVelocity.y);
        else if (direccionX < 0)
            rb.linearVelocity = new Vector2(-speedPersecucion, rb.linearVelocity.y);
    }

    void Atacar()
    {
        if (animator != null)
            animator.SetTrigger("ataque");

        Collider2D golpe = Physics2D.OverlapCircle(transform.position, 2f, playerLayer);

        if (golpe != null)
        {
            PlayerRespawn respawn = golpe.GetComponent<PlayerRespawn>();
            if (respawn != null)
                respawn.RecibirDanio();
        }
    }

    public void RecibirDanio()
    {
        if (muerto) return;

        vida--;

        BarraVidaFija barra = GetComponentInChildren<BarraVidaFija>(true);
        if (barra != null)
            barra.Mostrar();

        if (barraVida != null)
            barraVida.value = vida;

        if (animator != null)
            animator.SetTrigger("hurt");

        if (vida <= 0)
            Morir();
    }

    void Morir()
    {
        muerto = true;
        enabled = false;


        

        // Agregar puntos
        if (SistemaPuntos.instancia != null)
            SistemaPuntos.instancia.AgregarPuntos(100);

        BarraVidaFija barra = GetComponentInChildren<BarraVidaFija>(true);
        if (barra != null)
            barra.gameObject.SetActive(false);

        if (animator != null)
            animator.SetTrigger("morir");

        if (GetComponent<Collider2D>() != null)
            GetComponent<Collider2D>().enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 3f;
        }

        Destroy(gameObject, 1f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(new Vector2(transform.position.x + deteccionBorde, transform.position.y), Vector2.down);
        Gizmos.DrawRay(new Vector2(transform.position.x - deteccionBorde, transform.position.y), Vector2.down);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);
    }
}