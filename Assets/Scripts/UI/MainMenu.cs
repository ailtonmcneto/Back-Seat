using UnityEngine;
using UnityEngine.SceneManagement;

// Menu inicial. Os botões Jogar e Sair chamam estes métodos pelo OnClick (ligado no editor).
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Main";  // cena carregada pelo botão Jogar

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        // No editor, Application.Quit não fecha nada; o log mostra que o botão funcionou
        Debug.Log("Sair do jogo");
        Application.Quit();
    }
}
