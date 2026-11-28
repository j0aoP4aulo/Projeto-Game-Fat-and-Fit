using UnityEngine;

/// <summary>
/// Chave do level: ao ser coletada, o jogador passa a ter a chave que abre o fim da fase.
/// Mais um Collectible, com efeito diferente de Food e Poison.
///
/// Como usar: adicione a um objeto com Collider2D "Is Trigger" e coloque a chave em algum lugar do level.
/// </summary>
public class LevelKey : Collectible
{
    protected override void OnCollected(GameObject player)
    {
        if (player.TryGetComponent(out PlayerKeys keys))
            keys.AddKey();
    }
}
