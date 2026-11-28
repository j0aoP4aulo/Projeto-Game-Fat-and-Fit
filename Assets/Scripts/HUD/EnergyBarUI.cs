using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Barra de energia na tela. Apenas exibe o estado do PlayerEnergy (não tem lógica de jogo).
///
/// Como usar:
/// 1. Crie na Canvas um Slider (UI > Slider). Remova o objeto "Handle Slide Area",
///    desmarque "Interactable" e deixe os valores Min 0 / Max 1.
/// 2. Adicione este script ao Slider (ou a um objeto da Canvas) e preencha os campos.
/// 3. (Opcional) Arraste a imagem "Fill" do Slider para mudar a cor de verde para vermelho conforme a energia cai.
/// </summary>
public class EnergyBarUI : MonoBehaviour
{
    [SerializeField] private PlayerEnergy playerEnergy;
    [SerializeField] private Slider slider;

    [Header("Cor (opcional)")]
    [SerializeField] private Image fillImage;
    [SerializeField] private Color fullColor = Color.green;
    [SerializeField] private Color emptyColor = Color.red;

    private void Awake()
    {
        if (playerEnergy == null)
            playerEnergy = FindFirstObjectByType<PlayerEnergy>();

        slider.minValue = 0f;
        slider.maxValue = 1f;
    }

    private void OnEnable()
    {
        if (playerEnergy != null)
            playerEnergy.EnergyChanged += OnEnergyChanged;
    }

    private void OnDisable()
    {
        if (playerEnergy != null)
            playerEnergy.EnergyChanged -= OnEnergyChanged;
    }

    private void OnEnergyChanged(float current, float max)
    {
        float normalized = max > 0f ? current / max : 0f;
        slider.value = normalized;

        if (fillImage != null)
            fillImage.color = Color.Lerp(emptyColor, fullColor, normalized);
    }
}
