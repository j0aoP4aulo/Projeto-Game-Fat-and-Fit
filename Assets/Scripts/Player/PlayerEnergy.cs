using System;
using UnityEngine;

/// <summary>
/// Responsável apenas pela ENERGIA do jogador.
/// A energia diminui com o tempo, e quanto mais pesado o personagem, mais rápido ela acaba:
///
///   perda por segundo = Base Drain Per Second + (peso * Extra Drain Per Weight)
///
/// Quando chega a zero, o personagem é travado e o evento Depleted é disparado.
/// A energia para de cair quando o controle é desativado (fim do level ou game over).
///
/// Como usar: adicione este script ao jogador (junto com PlayerMovement2D e PlayerWeight).
/// </summary>
[RequireComponent(typeof(PlayerMovement2D))]
[RequireComponent(typeof(PlayerWeight))]
[RequireComponent(typeof(PlayerDeath))]
public class PlayerEnergy : MonoBehaviour
{
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float baseDrainPerSecond = 2f;
    [SerializeField] private float extraDrainPerWeight = 0.75f;

    private PlayerMovement2D movement;
    private PlayerWeight weight;
    private PlayerDeath death;
    private float currentEnergy;
    private bool depleted;

    public float CurrentEnergy => currentEnergy;
    public float MaxEnergy => maxEnergy;
    public float Normalized => maxEnergy > 0f ? currentEnergy / maxEnergy : 0f;
    public float DrainPerSecond => baseDrainPerSecond + weight.Weight * extraDrainPerWeight;
    public bool IsDepleted => depleted;

    /// <summary>Disparado quando a energia muda. Passa (energia atual, energia máxima).</summary>
    public event Action<float, float> EnergyChanged;

    /// <summary>Disparado uma vez quando a energia chega a zero.</summary>
    public event Action Depleted;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement2D>();
        weight = GetComponent<PlayerWeight>();
        death = GetComponent<PlayerDeath>();
        currentEnergy = maxEnergy;
    }

    private void Start()
    {
        // Atualiza a UI com o valor inicial
        EnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }

    private void Update()
    {
        if (depleted || !movement.ControlEnabled) return;

        currentEnergy = Mathf.Max(0f, currentEnergy - DrainPerSecond * Time.deltaTime);
        EnergyChanged?.Invoke(currentEnergy, maxEnergy);

        if (currentEnergy <= 0f)
        {
            depleted = true;
            Depleted?.Invoke();
            death.Die("Você ficou sem energia antes de chegar ao fim.");
        }
    }

    /// <summary>Recupera energia (não passa do máximo). Útil para itens futuros.</summary>
    public void Restore(float amount)
    {
        if (depleted) return;

        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + Mathf.Max(0f, amount));
        EnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }
}
