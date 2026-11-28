using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Menu principal simples, com botões Start e Sair.
///
/// Como usar:
/// 1. Crie uma cena nova para o menu (ex.: "MainMenu") com uma Canvas e dois botões (UI > Button - TextMeshPro).
/// 2. Adicione este script a um objeto da cena (ex.: na própria Canvas).
/// 3. No botão Start, ligue o evento OnClick a StartGame(); no botão Sair, a QuitGame().
/// 4. Preencha "Game Scene Name" com o nome exato da cena do jogo.
/// 5. Adicione as duas cenas em Build Profiles > Scene List (senão o LoadScene falha na build).
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Level1";

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
