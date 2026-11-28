using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Responsável apenas pelo MOVIMENTO do jogador: andar, pular e detectar o chão.
/// (Peso e quebra de blocos ficam em PlayerWeight e PlayerBlockBreaker.)
///
/// Como usar:
/// 1. Adicione este script ao jogador (com Collider2D; o Rigidbody2D é adicionado automaticamente).
/// 2. Crie um objeto filho vazio nos pés do jogador e arraste para "Ground Check".
/// 3. Coloque o chão (incluindo os blocos quebráveis) em uma Layer (ex.: "Ground") e selecione-a em "Ground Layer".
/// 4. Em Project Settings > Player > Active Input Handling, use "Input System Package (New)" ou "Both".
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerWeight))]
public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Pulo")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    [Header("Peso x altura do pulo")]
    [Tooltip("Fração da altura de pulo perdida por ponto de peso. 0.1 = perde 10% da altura a cada peso.")]
    [SerializeField, Range(0f, 0.5f)] private float jumpHeightLossPerWeight = 0.1f;
    [Tooltip("Fração mínima da altura de pulo, mesmo com muito peso. 0.25 = nunca pula menos que 25% da altura base.")]
    [SerializeField, Range(0f, 1f)] private float minJumpHeightFactor = 0.25f;

    [Header("Detecção de chão")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private PlayerWeight weight;
    private InputAction moveAction;
    private InputAction jumpAction;

    private float horizontalInput;
    private bool isGrounded;
    private bool facingRight = true;
    private float coyoteTimer;
    private float jumpBufferTimer;

    // Estado exposto somente para leitura (encapsulamento)
    public bool IsGrounded => isGrounded;
    public bool ControlEnabled { get; private set; } = true;

    /// <summary>Fração da altura de pulo base disponível com o peso atual (1 = altura total).</summary>
    public float JumpHeightFactor =>
        Mathf.Max(minJumpHeightFactor, 1f - weight.Weight * jumpHeightLossPerWeight);

    /// <summary>
    /// Velocidade de pulo com o peso atual. A altura do pulo é proporcional ao quadrado da velocidade,
    /// então usamos a raiz do fator para que a ALTURA (e não a força) caia na proporção definida.
    /// </summary>
    public float CurrentJumpForce => jumpForce * Mathf.Sqrt(JumpHeightFactor);
    public LayerMask GroundLayer => groundLayer;
    public Vector2 FeetPosition =>
        groundCheck != null ? (Vector2)groundCheck.position : (Vector2)transform.position;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        weight = GetComponent<PlayerWeight>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Remove o atrito do jogador para ele não "grudar" no chão/paredes
        var frictionless = new PhysicsMaterial2D("PlayerFrictionless")
        {
            friction = 0f,
            bounciness = 0f
        };
        foreach (var col in GetComponents<Collider2D>())
            col.sharedMaterial = frictionless;
        rb.sharedMaterial = frictionless;

        // Movimento: teclado (A/D e setas) + gamepad (analógico esquerdo)
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick/x");

        // Pulo: Espaço + botão sul do gamepad
        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }

    private void OnDestroy()
    {
        moveAction.Dispose();
        jumpAction.Dispose();
    }

    private void Update()
    {
        if (!ControlEnabled) return;

        // Leitura de input
        float raw = moveAction.ReadValue<float>();
        horizontalInput = Mathf.Abs(raw) > 0.1f ? Mathf.Sign(raw) : 0f;

        if (jumpAction.WasPressedThisFrame())
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        // Verifica se está no chão
        isGrounded = Physics2D.OverlapCircle(FeetPosition, groundCheckRadius, groundLayer);

        if (isGrounded)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        // Pulo
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, CurrentJumpForce);
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        // Pulo variável: soltar o botão corta o pulo
        if (jumpAction.WasReleasedThisFrame() && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);

        HandleFlip();
    }

    private void FixedUpdate()
    {
        float x = ControlEnabled ? horizontalInput * moveSpeed : 0f;
        rb.linearVelocity = new Vector2(x, rb.linearVelocity.y);
    }

    /// <summary>Para o personagem e desativa o controle (ex.: ao chegar no fim do level).</summary>
    public void Freeze()
    {
        ControlEnabled = false;
        horizontalInput = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    private void HandleFlip()
    {
        if (horizontalInput > 0f && !facingRight) Flip();
        else if (horizontalInput < 0f && facingRight) Flip();
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
