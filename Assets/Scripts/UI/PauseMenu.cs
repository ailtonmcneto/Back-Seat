using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Pausa da cena Main. Esc abre e fecha a tela de pausa.
// Pausado: o tempo do jogo para (Time.timeScale = 0) e os scripts de agir do jogador
// ficam desligados, para o clique nos botões não virar golpe nem girar a mira.
// Não abre com o jogador morto nem com a tela de fim na tela.
// Fica num objeto sempre ligado; o painel (panel) é que liga e desliga.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;                  // tela de pausa (começa desligada)
    [SerializeField] private GameObject[] blockers;             // telas que impedem a pausa (morte, fim)
    [SerializeField] private string menuSceneName = "Menu";     // cena do botão "Sair da fase"

    private bool paused;
    private bool playerDead;
    private Behaviour[] playerScripts;   // movimento, mira, ataque e pegar arma do jogador

    private void OnEnable()
    {
        GameEvents.PlayerDied += OnPlayerDied;
    }

    private void OnDisable()
    {
        GameEvents.PlayerDied -= OnPlayerDied;
    }

    private void Start()
    {
        if (panel != null) panel.SetActive(false);
        Time.timeScale = 1f;

        // Guarda os scripts de agir do jogador para desligar na pausa
        GameObject player = GameObject.FindGameObjectWithTag(Names.PlayerTag);
        if (player != null)
        {
            playerScripts = new Behaviour[]
            {
                player.GetComponent<PlayerMovement>(),
                player.GetComponent<PlayerAim>(),
                player.GetComponent<PlayerAttack>(),
                player.GetComponent<PlayerPickup>(),
            };
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
        {
            return;
        }

        if (paused)
        {
            Resume();
        }
        else if (CanPause())
        {
            Pause();
        }
    }

    // Ligado no OnClick do botão Continuar (e no Esc com a pausa aberta)
    public void Resume()
    {
        paused = false;
        if (panel != null) panel.SetActive(false);
        Time.timeScale = 1f;
        SetPlayerScripts(true);
    }

    // Ligado no OnClick do botão "Sair da fase": volta ao menu
    public void QuitToMenu()
    {
        Time.timeScale = 1f;   // sem isso o menu abriria congelado
        SceneManager.LoadScene(menuSceneName);
    }

    // Ligado no OnClick do botão "Sair do jogo"
    public void QuitGame()
    {
        Time.timeScale = 1f;
        Debug.Log("Sair do jogo");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // no editor, para o Play
#endif
    }

    private void Pause()
    {
        paused = true;
        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;
        SetPlayerScripts(false);
    }

    private bool CanPause()
    {
        if (playerDead) return false;
        if (blockers != null)
        {
            foreach (GameObject blocker in blockers)
            {
                if (blocker != null && blocker.activeInHierarchy) return false;
            }
        }
        return true;
    }

    private void OnPlayerDied()
    {
        playerDead = true;
    }

    private void SetPlayerScripts(bool on)
    {
        if (playerScripts == null || playerDead) return;
        foreach (Behaviour script in playerScripts)
        {
            if (script != null) script.enabled = on;
        }
    }

    // Garante que o tempo volta ao normal se a cena for trocada com o jogo pausado
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
