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
    public float lowJumpMultiplier = 3f; // más alto = más corto el salto al soltar

    private float horizontalMove;

    public Transform feetPos;
    public LayerMask whatIsGround;
    public float airControl = 0.5f; // control en el aire

    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    void Update()
    {

        
        // Movimiento
        horizontalMove = 0;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            horizontalMove = -1;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            horizontalMove = 1;

        bool enSuelo = Physics2D.OverlapCircle(feetPos.position, 0.2f, whatIsGround);

        // SALTO INICIAL
        if (Keyboard.current.spaceKey.wasPressedThisFrame && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // SALTO VARIABLE (clave)
        if (rb.linearVelocity.y > 0 && Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        // CAÍDA MÁS NATURAL
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }

        // Girar personaje según dirección
        if (horizontalMove < 0 && facingRight)
        {
            Flip();
        }
        else if (horizontalMove > 0 && !facingRight)
        {
            Flip();
        }

        if (animator != null)
        {
            animator.SetFloat("speed", Mathf.Abs(horizontalMove));

        }

        // ATAQUE con tecla C
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            if (animator != null)
            {
                animator.SetTrigger("ataque");
            }
        }
    }

    void FixedUpdate()
    {
        
        float control = Physics2D.OverlapCircle(feetPos.position, 0.2f, whatIsGround) ? 1f : airControl;
        rb.linearVelocity = new Vector2(horizontalMove * speed, rb.linearVelocity.y);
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