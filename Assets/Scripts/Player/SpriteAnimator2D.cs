using UnityEngine;

/// <summary>
/// Troca os sprites do personagem conforme o estado: parado, andando, pulando e caindo.
/// Possui dois conjuntos de sprites: o normal e o "pesado" (usado quando o jogador fica pesado).
///
/// Como usar:
/// 1. Adicione este script ao mesmo objeto do PlayerMovement2D e do PlayerWeight.
/// 2. Arraste o SpriteRenderer do personagem para "Sprite Renderer"
///    (se deixar vazio, ele procura no próprio objeto ou nos filhos).
/// 3. Preencha os dois conjuntos (Normal Set e Heavy Set).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerMovement2D))]
[RequireComponent(typeof(PlayerWeight))]
public class SpriteAnimator2D : MonoBehaviour
{
    [System.Serializable]
    public class SpriteSet
    {
        public Sprite idle;
        public Sprite[] walk;
        public Sprite jump;
        public Sprite fall;
    }

    [Header("Referências")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Sprites")]
    [SerializeField] private SpriteSet normalSet;
    [SerializeField] private SpriteSet heavySet;

    [Header("Configuração")]
    [SerializeField] private float framesPerSecond = 10f;
    [SerializeField] private float moveThreshold = 0.1f;
    [SerializeField] private float airThreshold = 0.1f;

    private Rigidbody2D rb;
    private PlayerMovement2D movement;
    private PlayerWeight weight;
    private float walkTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement2D>();
        weight = GetComponent<PlayerWeight>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (spriteRenderer == null) return;

        // Escolhe o conjunto de sprites conforme o peso
        SpriteSet set = weight.IsHeavy ? heavySet : normalSet;

        // No ar: pulo ou queda
        if (!movement.IsGrounded)
        {
            walkTimer = 0f;

            if (rb.linearVelocity.y < -airThreshold && set.fall != null)
                spriteRenderer.sprite = set.fall;
            else if (set.jump != null)
                spriteRenderer.sprite = set.jump;

            return;
        }

        // No chão: andando
        bool isMoving = Mathf.Abs(rb.linearVelocity.x) > moveThreshold;

        if (isMoving && set.walk != null && set.walk.Length > 0)
        {
            walkTimer += Time.deltaTime;
            int frame = (int)(walkTimer * framesPerSecond) % set.walk.Length;
            spriteRenderer.sprite = set.walk[frame];
        }
        else
        {
            walkTimer = 0f;
            if (set.idle != null)
                spriteRenderer.sprite = set.idle;
        }
    }
}
