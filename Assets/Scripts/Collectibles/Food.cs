using UnityEngine;

/// <summary>
/// Alimento: ao ser coletado, o jogador "come" e ganha peso.
/// </summary>
public class Food : Collectible
{
    [SerializeField] private int weightAmount = 1;

    protected override void OnCollected(GameObject player)
    {
        if (player.TryGetComponent(out PlayerWeight weight))
            weight.Comer(weightAmount);
    }
}
