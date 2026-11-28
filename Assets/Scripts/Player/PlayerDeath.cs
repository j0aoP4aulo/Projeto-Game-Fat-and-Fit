using System;
using UnityEngine;

/// <summary>
/// Responsável apenas pela MORTE do jogador.
/// Qualquer coisa que mate o jogador (falta de energia, espinhos, etc.) chama Die() com o motivo.
/// A morte trava o personagem e dispara o evento Died, que a tela de fim de jogo escuta.
///
/// Como usar: adicione este script ao jogador.
/// </summary>
[RequireComponent(typeof(PlayerMovement2D))]
public class PlayerDeath : MonoBehaviour
{
    private PlayerMovement2D movement;

    public bool IsDead { get; private set; }

    /// <summary>Disparado uma vez quando o jogador morre. Passa o motivo da morte.</summary>
    public event Action<string> Died;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement2D>();
    }

    /// <summary>
    /// Mata o jogador. Ignorado se ele já morreu ou se o controle já foi desativado
    /// (por exemplo, depois de concluir o level).
    /// </summary>
    public void Die(string reason = "Você morreu.")
    {
        if (IsDead || !movement.ControlEnabled) return;

        IsDead = true;
        movement.Freeze();
        Died?.Invoke(reason);
    }
}
