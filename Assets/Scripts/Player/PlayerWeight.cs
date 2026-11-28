using System;
using UnityEngine;

/// <summary>
/// Responsável apenas pelo PESO do jogador.
/// Ao chegar no peso mínimo, o jogador fica "pesado" (IsHeavy), o que troca os sprites
/// e libera a habilidade de quebrar blocos.
///
/// Como usar: adicione este script ao jogador.
/// </summary>
public class PlayerWeight : MonoBehaviour
{
    [SerializeField] private int weight = 0;
    [SerializeField] private int weightToBecomeHeavy = 4;

    public int Weight => weight;
    public bool IsHeavy => weight >= weightToBecomeHeavy;

    /// <summary>Disparado sempre que o peso muda. Passa o novo valor.</summary>
    public event Action<int> WeightChanged;

    /// <summary>Come um alimento: aumenta o peso (por padrão em 1).</summary>
    public void Comer(int amount = 1)
    {
        weight += Mathf.Max(0, amount);
        WeightChanged?.Invoke(weight);
    }

    /// <summary>Perde peso (nunca abaixo de 0).</summary>
    public void Emagrecer(int amount = 1)
    {
        weight = Mathf.Max(0, weight - Mathf.Max(0, amount));
        WeightChanged?.Invoke(weight);
    }
}
