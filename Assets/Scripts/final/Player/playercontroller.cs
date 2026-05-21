using UnityEngine;
using UnityEngine.InputSystem;

public class playerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool facingRight = true;

    public float speed = 8f;
    public float jumpForce = 13f;

    [Header("Salto variable")]
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 3f;

    // 🔥 NUEVO: límites del mapa
    [Header("Límites del mapa")]
    public float limiteIzquierdo = 0f;
    public float limiteDerecho = 50f;

    private float horizontalMove;

    public Transform feetPos;
    public LayerMask whatIsGround;
    public float airControl = 0.5f;

    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        horizontalMove = 0;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            horizontalMove = -1;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            horizontalMove = 1;

        bool enSuelo = Physics2D.OverlapCircle(feetPos.position, 0.2f, whatIsGround);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (rb.linearVelocity.y > 0 && Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }

        if (horizontalMove < 0 && facingRight) Flip();
        else if (horizontalMove > 0 && !facingRight) Flip();

        if (animator != null)
            animator.SetFloat("speed", Mathf.Abs(horizontalMove));

        if (Keyboard.current.cKey.wasPressedThisFrame)
            if (animator != null)
                animator.SetTrigger("ataque");
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalMove * speed, rb.linearVelocity.y);

        // Evitar que el jugador se hunda al chocar con enemigos
        float clampedY = Mathf.Max(rb.linearVelocity.y, -20f);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, clampedY);
    }

    void Flip()
    {
        facingRight = !facingRight;
        transform.localScale = new Vector3(
            -transform.localScale.x,
            transform.localScale.y,
            transform.localScale.z
        );
    }
}