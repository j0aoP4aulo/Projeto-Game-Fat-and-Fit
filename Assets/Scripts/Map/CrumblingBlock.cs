using System.Collections;
using UnityEngine;

/// <summary>
/// Bloco que desmorona: ao ser quebrado, espera um instante antes de sumir.
/// Herda de BreakableBlock e sobrescreve o método Break().
/// </summary>
public class CrumblingBlock : BreakableBlock
{
    [SerializeField] private float crumbleDelay = 0.4f;

    private bool isCrumbling;

    public override void Break()
    {
        if (isCrumbling) return;

        isCrumbling = true;
        StartCoroutine(CrumbleRoutine());
    }

    private IEnumerator CrumbleRoutine()
    {
        yield return new WaitForSeconds(crumbleDelay);
        base.Break();
    }
}
