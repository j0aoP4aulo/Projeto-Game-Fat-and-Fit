using UnityEngine;

/// <summary>
/// Veneno: ao ser coletado, o jogador perde peso.
/// Mesma interface de Food (ambos são Collectible), mas comportamento diferente.
/// </summary>
public class Poison : Collectible
{
    [SerializeField] private int weightLoss = 1;

    protected override void OnCollected(GameObject player)
    {
        if (player.TryGetComponent(out PlayerWeight weight))
            weight.Emagrecer(weightLoss);
    }
}
