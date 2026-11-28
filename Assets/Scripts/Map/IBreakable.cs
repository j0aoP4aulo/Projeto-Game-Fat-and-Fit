/// <summary>
/// Contrato para qualquer objeto que o jogador possa quebrar.
/// O jogador só conhece esta interface, nunca as classes concretas.
/// </summary>
public interface IBreakable
{
    /// <summary>Indica se um jogador com este peso consegue quebrar o objeto.</summary>
    bool CanBeBrokenBy(int playerWeight);

    /// <summary>Quebra o objeto.</summary>
    void Break();
}
