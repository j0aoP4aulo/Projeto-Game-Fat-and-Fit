using UnityEngine;

/// <summary>
/// Bloco reforçado: só quebra se o jogador tiver peso suficiente.
/// Herda de BreakableBlock e sobrescreve a regra de quebra.
/// </summary>
public class ReinforcedBlock : BreakableBlock
{
    [SerializeField] private int requiredWeight = 6;

    public override bool CanBeBrokenBy(int playerWeight) => playerWeight >= requiredWeight;
}
