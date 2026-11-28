using UnityEngine;

/// <summary>
/// Cria, por código, um efeito de partículas de madeira quebrando (lascas marrons que voam e caem).
/// Não precisa de prefab nem de arte: o GameObject e o ParticleSystem são instanciados e configurados
/// aqui, e o próprio efeito se destrói quando termina.
///
/// Uso: WoodBreakEffect.Spawn(posição, spriteRendererDoBloco);
/// </summary>
public static class WoodBreakEffect
{
    private static readonly Color LightWood = new Color(0.78f, 0.55f, 0.30f);
    private static readonly Color DarkWood = new Color(0.45f, 0.28f, 0.14f);

    private static Material fallbackMaterial;

    /// <summary>
    /// Instancia o efeito na posição indicada.
    /// "source" é opcional: se informado, o efeito usa o mesmo material, a mesma Sorting Layer
    /// e a escala do sprite do bloco (assim funciona em qualquer render pipeline e aparece na frente dele).
    /// </summary>
    public static ParticleSystem Spawn(Vector3 position, SpriteRenderer source = null)
    {
        var go = new GameObject("WoodBreakEffect");
        go.transform.position = source != null ? source.bounds.center : position;

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // para poder configurar a duração

        float scale = source != null
            ? Mathf.Max(0.1f, Mathf.Max(source.bounds.size.x, source.bounds.size.y))
            : 1f;

        // Configuração geral
        var main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.playOnAwake = false;
        main.stopAction = ParticleSystemStopAction.Destroy;   // some sozinho ao terminar
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 5.5f);
        main.gravityModifier = 1.5f;
        main.startColor = new ParticleSystem.MinMaxGradient(DarkWood, LightWood);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);

        // Lascas retangulares (largura maior que altura)
        main.startSize3D = true;
        main.startSizeX = new ParticleSystem.MinMaxCurve(0.14f * scale, 0.26f * scale);
        main.startSizeY = new ParticleSystem.MinMaxCurve(0.05f * scale, 0.10f * scale);
        main.startSizeZ = new ParticleSystem.MinMaxCurve(0.1f * scale);

        // Uma única explosão de partículas
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)10, (short)16) });

        // Saem do centro para fora, no plano 2D
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.3f * scale;
        shape.radiusThickness = 1f;

        // Giram enquanto caem
        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-8f, 8f);

        // Encolhem até sumir
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        // Renderização
        var psr = go.GetComponent<ParticleSystemRenderer>();
        psr.renderMode = ParticleSystemRenderMode.Billboard;
        psr.sharedMaterial = source != null ? source.sharedMaterial : GetFallbackMaterial();
        psr.sortingLayerID = source != null ? source.sortingLayerID : 0;
        psr.sortingOrder = source != null ? source.sortingOrder + 1 : 10;

        ps.Play();
        return ps;
    }

    private static Material GetFallbackMaterial()
    {
        if (fallbackMaterial == null)
            fallbackMaterial = new Material(Shader.Find("Sprites/Default"));

        return fallbackMaterial;
    }
}
