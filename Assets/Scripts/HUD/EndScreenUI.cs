using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Tela exibida no fim da partida: "Level concluído" ou "Fim de jogo" (morte por falta de energia, espinhos, etc.).
/// Tem dois botões: tentar de novo (Restart) e voltar ao menu (BackToMenu).
///
/// Como usar:
/// 1. Na Canvas, crie um Panel (inicialmente pode estar ativo, o script o esconde) com um título,
///    um texto de detalhes e dois botões.
/// 2. Adicione este script à CANVAS (ou outro objeto sempre ativo), NÃO ao próprio painel
///    (se o painel for desativado, o script desativado não conseguiria reabri-lo).
/// 3. Nos botões, ligue o evento OnClick a Restart() e BackToMenu().
/// </summary>
public class EndScreenUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text detailsText;
    [SerializeField] private PlayerDeath playerDeath;
    [SerializeField] private string menuSceneName = "MainMenu";

    private void Awake()
    {
        if (playerDeath == null)
            playerDeath = FindFirstObjectByType<PlayerDeath>();

        panel.SetActive(false);
    }

    private void Start()
    {
        // Inscreve nos eventos no Start, quando o ScoreManager já criou o Instance
        if (playerDeath != null)
            playerDeath.Died += OnPlayerDied;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.LevelFinished += OnLevelFinished;
    }

    private void OnDestroy()
    {
        if (playerDeath != null)
            playerDeath.Died -= OnPlayerDied;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.LevelFinished -= OnLevelFinished;
    }

    private void OnPlayerDied(string reason)
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.StopTimer();

        Show("Fim de jogo", reason);
    }

    private void OnLevelFinished()
    {
        ScoreManager score = ScoreManager.Instance;

        Show("Level concluído!",
            $"Tempo: {ScoreManager.FormatTime(score.ElapsedTime)}\n" +
            $"Pontos: {score.FinalScore}\n" +
            $"Recorde: {score.BestScore}");
    }

    private void Show(string title, string details)
    {
        if (titleText != null) titleText.text = title;
        if (detailsText != null) detailsText.text = details;
        panel.SetActive(true);
    }

    // Ligar aos botões pelo evento OnClick

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded(menuSceneName))
        {
            Debug.LogError($"EndScreenUI: a cena '{menuSceneName}' não foi encontrada. Confira o nome em " +
                           "'Menu Scene Name' e se ela está em Build Profiles > Scene List.", this);
            return;
        }

        SceneManager.LoadScene(menuSceneName);
    }
}
