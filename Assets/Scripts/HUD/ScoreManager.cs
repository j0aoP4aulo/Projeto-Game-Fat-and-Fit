using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla o cronômetro do level e a pontuação, baseada na velocidade para chegar ao fim.
///
/// Pontuação = Max Score - (segundos além do Par Time * Points Lost Per Second), nunca abaixo de 0.
/// Ou seja: terminar dentro do Par Time dá a pontuação máxima; quanto mais demora, menos pontos.
/// Durante o jogo, a pontuação exibida é a que o jogador ganharia se terminasse naquele instante.
///
/// Como usar:
/// 1. Crie um objeto vazio na cena (ex.: "ScoreManager") e adicione este script. Deve haver só um por cena.
/// 2. Arraste textos TextMeshPro da Canvas para mostrar tempo, pontuação e recorde na tela.
/// 3. Coloque um LevelGoal no fim do level.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Pontuação")]
    [SerializeField] private int maxScore = 10000;
    [SerializeField] private float parTime = 30f;           // tempo (s) para ganhar a pontuação máxima
    [SerializeField] private float pointsLostPerSecond = 100f;

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bestScoreText;

    public float ElapsedTime { get; private set; }
    public bool IsRunning { get; private set; }
    public bool Finished { get; private set; }
    public int FinalScore { get; private set; }
    public int BestScore { get; private set; }

    /// <summary>Pontuação que o jogador teria se terminasse agora (ou a final, se já terminou).</summary>
    public int CurrentScore => Finished ? FinalScore : CalculateScore(ElapsedTime);

    /// <summary>Disparado quando o jogador conclui o level.</summary>
    public event Action LevelFinished;

    private string BestScoreKey => "BestScore_" + SceneManager.GetActiveScene().name;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);

        if (bestScoreText != null && BestScore > 0)
            bestScoreText.text = $"Recorde: {BestScore}";

        StartTimer();
    }

    private void Update()
    {
        if (!IsRunning) return;

        ElapsedTime += Time.deltaTime;
        RefreshUI();
    }

    public void StartTimer()
    {
        ElapsedTime = 0f;
        IsRunning = true;
        Finished = false;
        RefreshUI();
    }

    /// <summary>Para o cronômetro sem calcular pontuação (usado no game over).</summary>
    public void StopTimer()
    {
        IsRunning = false;
    }

    /// <summary>Chamado ao chegar no fim do level: para o cronômetro e calcula a pontuação final.</summary>
    public void FinishLevel()
    {
        if (Finished || !IsRunning) return;

        IsRunning = false;
        Finished = true;
        FinalScore = CalculateScore(ElapsedTime);

        if (FinalScore > BestScore)
        {
            BestScore = FinalScore;
            PlayerPrefs.SetInt(BestScoreKey, BestScore);
            PlayerPrefs.Save();
        }

        RefreshUI();
        if (bestScoreText != null) bestScoreText.text = $"Recorde: {BestScore}";

        Debug.Log($"Level concluído em {FormatTime(ElapsedTime)} | Pontuação: {FinalScore}");
        LevelFinished?.Invoke();
    }

    private void RefreshUI()
    {
        if (timerText != null) timerText.text = FormatTime(ElapsedTime);
        if (scoreText != null) scoreText.text = $"Pontos: {CurrentScore}";
    }

    private int CalculateScore(float time)
    {
        float overtime = Mathf.Max(0f, time - parTime);
        float score = maxScore - overtime * pointsLostPerSecond;
        return Mathf.Max(0, Mathf.RoundToInt(score));
    }

    public static string FormatTime(float time)
    {
        int minutes = (int)(time / 60f);
        float seconds = time % 60f;
        return $"{minutes:00}:{seconds:00.00}";
    }
}
