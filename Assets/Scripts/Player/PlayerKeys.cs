using System;
using UnityEngine;

/// <summary>
/// Responsável apenas pelas CHAVES do jogador.
/// O level só pode ser concluído quando o jogador tem todas as chaves exigidas
/// (por padrão, uma por level).
///
/// Como usar: adicione este script ao jogador. A contagem recomeça a cada level,
/// pois o jogador é criado de novo quando a cena carrega.
/// </summary>
public class PlayerKeys : MonoBehaviour
{
    [SerializeField] private int keysRequired = 1;

    private int keysCollected;

    public int KeysCollected => keysCollected;
    public int KeysRequired => keysRequired;
    public bool HasAllKeys => keysCollected >= keysRequired;

    /// <summary>Disparado quando a quantidade de chaves muda. Passa (coletadas, necessárias).</summary>
    public event Action<int, int> KeysChanged;

    private void Start()
    {
        // Atualiza a UI com o valor inicial
        KeysChanged?.Invoke(keysCollected, keysRequired);
    }

    public void AddKey(int amount = 1)
    {
        keysCollected += Mathf.Max(0, amount);
        KeysChanged?.Invoke(keysCollected, keysRequired);
    }
}
