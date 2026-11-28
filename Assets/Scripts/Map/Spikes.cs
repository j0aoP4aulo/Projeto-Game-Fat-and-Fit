using UnityEngine;

/// <summary>
/// Espinhos: matam o jogador instantaneamente ao tocá-lo.
/// Funciona tanto com Collider2D "Is Trigger" quanto com collider sólido.
///
/// Como usar:
/// 1. Adicione a um objeto com sprite de espinhos e um Collider2D.
/// 2. Dica: deixe o collider um pouco MENOR que o sprite (só a parte das pontas),
///    para a colisão parecer justa para o jogador.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Spikes : MonoBehaviour
{
    [SerializeField] private string deathMessage = "Você foi espetado pelos espinhos!";

    // Collider marcado como trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        TryKill(other);
    }

    // Collider sólido
    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryKill(collision.collider);
    }

    private void TryKill(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerDeath death))
            death.Die(deathMessage);
    }
}
