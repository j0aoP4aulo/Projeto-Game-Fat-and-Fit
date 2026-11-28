using UnityEngine;

/// <summary>
/// Bloco quebrável padrão: qualquer jogador pesado consegue quebrar, e ele some na hora,
/// soltando lascas de madeira.
/// Serve de classe base para variações (ReinforcedBlock, CrumblingBlock), que sobrescrevem
/// o comportamento (herança + polimorfismo).
///
/// Como usar: adicione a um bloco com Collider2D, na mesma Layer do chão (a "Ground Layer" do jogador).
/// Use apenas UM componente de bloco quebrável por objeto.
/// </summary>
[DisallowMultipleComponent]
public class BreakableBlock : MonoBehaviour, IBreakable
{
    [Tooltip("Efeito próprio (prefab) criado ao quebrar. Se ficar vazio, usa o efeito de madeira gerado por código.")]
    [SerializeField] private GameObject breakEffect;

    [Tooltip("Usa o efeito de madeira gerado por código quando não houver um prefab de efeito.")]
    [SerializeField] private bool useWoodEffect = true;

    public virtual bool CanBeBrokenBy(int playerWeight) => true;

    public virtual void Break()
    {
        SpawnBreakEffect();
        Destroy(gameObject);
    }

    /// <summary>
    /// Cria o efeito visual de quebra. Subclasses podem sobrescrever
    /// (ex.: um bloco de pedra soltando outro tipo de partículas).
    /// </summary>
    protected virtual void SpawnBreakEffect()
    {
        if (breakEffect != null)
        {
            Instantiate(breakEffect, transform.position, Quaternion.identity);
        }
        else if (useWoodEffect)
        {
            WoodBreakEffect.Spawn(transform.position, GetComponentInChildren<SpriteRenderer>());
        }
    }
}
