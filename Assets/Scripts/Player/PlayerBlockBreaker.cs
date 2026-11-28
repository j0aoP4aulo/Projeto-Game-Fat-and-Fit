using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Responsável apenas por QUEBRAR BLOCOS: quando o jogador está pesado e pressiona S,
/// quebra tudo que implementa IBreakable logo abaixo dos pés (se o objeto permitir).
///
/// Não conhece nenhuma classe concreta de bloco: depende só da interface IBreakable (polimorfismo).
///
/// Como usar: adicione este script ao jogador, junto com PlayerMovement2D e PlayerWeight.
/// </summary>
[RequireComponent(typeof(PlayerMovement2D))]
[RequireComponent(typeof(PlayerWeight))]
public class PlayerBlockBreaker : MonoBehaviour
{
    [Header("Área de quebra (abaixo do Ground Check)")]
    [SerializeField] private Vector2 breakBoxSize = new Vector2(0.8f, 0.3f);
    [SerializeField] private float breakBoxOffset = 0.15f;

    private PlayerMovement2D movement;
    private PlayerWeight weight;
    private InputAction breakAction;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement2D>();
        weight = GetComponent<PlayerWeight>();

        // Quebrar bloco: S (+ botão leste do gamepad)
        breakAction = new InputAction("Break", InputActionType.Button);
        breakAction.AddBinding("<Keyboard>/s");
        breakAction.AddBinding("<Gamepad>/buttonEast");
    }

    private void OnEnable() => breakAction.Enable();
    private void OnDisable() => breakAction.Disable();
    private void OnDestroy() => breakAction.Dispose();

    private void Update()
    {
        if (!movement.ControlEnabled) return;

        if (breakAction.WasPressedThisFrame() && weight.IsHeavy)
            BreakBlocksBelow();
    }

    private void BreakBlocksBelow()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            GetBoxCenter(movement.FeetPosition), breakBoxSize, 0f, movement.GroundLayer);

        foreach (Collider2D hit in hits)
        {
            // Polimorfismo: não importa qual tipo de bloco é, só que é IBreakable
            if (hit.TryGetComponent(out IBreakable breakable) && breakable.CanBeBrokenBy(weight.Weight))
                breakable.Break();
        }
    }

    private Vector2 GetBoxCenter(Vector2 feet)
    {
        return feet + Vector2.down * (breakBoxOffset + breakBoxSize.y * 0.5f);
    }

    private void OnDrawGizmosSelected()
    {
        var move = GetComponent<PlayerMovement2D>();
        if (move == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(GetBoxCenter(move.FeetPosition), breakBoxSize);
    }
}
