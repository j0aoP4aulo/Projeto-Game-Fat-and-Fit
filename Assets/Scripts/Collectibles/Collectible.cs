using UnityEngine;

/// <summary>
/// Classe base abstrata para qualquer item coletável.
/// Padrão Template Method: esta classe cuida do "esqueleto" (detectar o jogador, chamar o efeito,
/// destruir o item) e cada subclasse define apenas o efeito em OnCollected().
///
/// O jogador é reconhecido pelo componente PlayerMovement2D. A subclasse recebe o GameObject do
/// jogador e pega o componente de que precisa (PlayerWeight, PlayerKeys, etc.).
///
/// IMPORTANTE: cada item deve ser um objeto SEPARADO, com seu próprio Collider2D (Is Trigger)
/// e seu próprio script. Não coloque o script em um objeto pai que agrupa vários itens,
/// senão coletar um destrói todos.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public abstract class Collectible : MonoBehaviour
{
    private bool collected;

    protected virtual void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    protected virtual void Awake()
    {
        // Ajuda a achar o erro mais comum: vários itens agrupados sob um mesmo objeto
        if (GetComponentsInChildren<Collider2D>().Length > 1)
        {
            Debug.LogWarning(
                $"[{name}] Há mais de um Collider2D neste objeto ou nos filhos. " +
                "Cada coletável deve ser um objeto separado, com seu próprio collider e script.", this);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Evita coletar duas vezes (ex.: jogador com mais de um collider)
        if (collected) return;
        if (!other.TryGetComponent(out PlayerMovement2D player)) return;

        collected = true;
        OnCollected(player.gameObject);
        Destroy(gameObject);
    }

    /// <summary>Efeito do item sobre o jogador. Cada subclasse implementa o seu.</summary>
    protected abstract void OnCollected(GameObject player);
}
