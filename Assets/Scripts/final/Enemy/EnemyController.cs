using UnityEngine;
using UnityEngine.UI;

public class EnemyController2 : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 2.5f;
    public float speedPersecucion = 4.5f;
    public LayerMask groundLayer;
    public float deteccionBorde = 0.4f;
    public float rangoDeteccion = 6f;

    [Header("Vida")]
    public int vida = 7;
    public Slider barraVida;

    [Header("Ataque")]
    public float rangoAtaque = 1.2f;
    public float cooldownAtaque = 0.6f;
    public float tiempoGolpe = 0.2f; // tiempo después de iniciar ataque que aplica daño
    public LayerMask playerLayer;

    private Transform player;
    private Animator animator;
    private Rigidbody2D rb;
    private bool muerto = false;
    private bool moviendoDerecha = true;
    private bool persiguiendo = false;
    private bool puedeMoverDerecha = true;
    private bool puedeMoverIzquierda = true;
    private float timerAtaque = 0f;
    private bool golpeAplicado = false; // controla que el daño se aplique una sola vez por ataque

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        rb.freezeRotation = true;
        rb.gravityScale = 1f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        Physics2D.IgnoreLayerCollision(
            LayerMask.NameToLayer("Enemy"),
            LayerMask.NameToLayer("Player"),
            true
        );

        if (barraVida != null)
        {
            barraVida.maxValue = vida;
            barraVida.value = vida;
        }
    }

    void FixedUpdate()
    {
        if (muerto || player == null) return;

        DetectarBordes();

        float distancia = Vector2.Distance(transform.position, player.position);
        persiguiendo = distancia <= rangoDeteccion;

        if (persiguiendo)
            VoltearHaciaJugador();

        if (distancia <= rangoAtaque)
        {
            rb.linearVelocity = new Vector2(
                Mathf.MoveTowards(rb.linearVelocity.x, 0f, 8f * Time.fixedDeltaTime),
                rb.linearVelocity.y
            );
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

    void Update()
    {
        if (muerto || player == null) return;

        float distancia = Vector2.Distance(transform.position, player.position);
        timerAtaque += Time.deltaTime;

        if (animator != null)
            animator.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x) > 0.1f ? 1f : 0f);

        // Iniciar ataque
        if (distancia <= rangoAtaque && timerAtaque >= cooldownAtaque)
        {
            IniciarAtaque();
            timerAtaque = 0f;
            golpeAplicado = false;
        }

        // Aplicar daño solo una vez después del tiempoGolpe
        if (!golpeAplicado && timerAtaque >= tiempoGolpe && timerAtaque < cooldownAtaque)
        {
            float distanciaActual = Vector2.Distance(transform.position, player.position);
            if (distanciaActual <= rangoAtaque)
            {
                AplicarDanio();
                golpeAplicado = true;
            }
        }
    }

    void DetectarBordes()
    {
        Vector2 bordeDerecha = new Vector2(
            transform.position.x + deteccionBorde,
            transform.position.y - 0.1f
        );
        Vector2 bordeIzquierda = new Vector2(
            transform.position.x - deteccionBorde,
            transform.position.y - 0.1f
        );

        puedeMoverDerecha = Physics2D.Raycast(bordeDerecha, Vector2.down, 0.5f, groundLayer);
        puedeMoverIzquierda = Physics2D.Raycast(bordeIzquierda, Vector2.down, 0.5f, groundLayer);

        if (!puedeMoverDerecha && moviendoDerecha)
            moviendoDerecha = false;
        if (!puedeMoverIzquierda && !moviendoDerecha)
            moviendoDerecha = true;
    }

    void Patrullar()
    {
        float velocidadObjetivo = moviendoDerecha ? speed : -speed;

        rb.linearVelocity = new Vector2(
            Mathf.MoveTowards(rb.linearVelocity.x, velocidadObjetivo, 6f * Time.fixedDeltaTime),
            rb.linearVelocity.y
        );

        if (moviendoDerecha)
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

    void Perseguir()
    {
        float direccionX = player.position.x - transform.position.x;
        float velocidadObjetivo = Mathf.Sign(direccionX) * speedPersecucion;

        bool puedeMoverse = (direccionX > 0 && puedeMoverDerecha) ||
                            (direccionX < 0 && puedeMoverIzquierda);

        if (puedeMoverse)
            rb.linearVelocity = new Vector2(
                Mathf.MoveTowards(rb.linearVelocity.x, velocidadObjetivo, 8f * Time.fixedDeltaTime),
                rb.linearVelocity.y
            );
        else
            rb.linearVelocity = new Vector2(
                Mathf.MoveTowards(rb.linearVelocity.x, 0f, 8f * Time.fixedDeltaTime),
                rb.linearVelocity.y
            );
    }

    void VoltearHaciaJugador()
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

    void IniciarAtaque()
    {
        if (animator != null)
            animator.SetTrigger("ataque");
    }

    void AplicarDanio()
    {
        Collider2D golpe = Physics2D.OverlapCircle(
            transform.position, rangoAtaque, playerLayer
        );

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
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        Destroy(gameObject, 1f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(new Vector2(transform.position.x + deteccionBorde, transform.position.y - 0.1f), Vector2.down * 0.5f);
        Gizmos.DrawRay(new Vector2(transform.position.x - deteccionBorde, transform.position.y - 0.1f), Vector2.down * 0.5f);
    }
}