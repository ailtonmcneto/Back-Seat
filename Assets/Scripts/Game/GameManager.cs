using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Regras da sala: conta os inimigos vivos, abre a saída quando a sala fica limpa,
// mostra a tela de morte (R reinicia) e a tela de fim de fase (Enter volta ao menu).
// Um GameManager por cena. Só ativa e desativa objetos; os textos são montados no editor.
public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject exitBlock;           // bloqueio sólido sobre o vão da saída
    [SerializeField] private GameObject deathScreen;         // "VOCÊ MORREU — [R] PARA REINICIAR"
    [SerializeField] private GameObject roomClearedMessage;  // "SALA LIMPA — VOLTE AO CARRO"
    [SerializeField] private GameObject endScreen;           // fundo preto, "[Enter] continuar"
    [SerializeField] private float deathScreenDelay = 0.5f;  // segundos entre a morte e a tela de morte
    [SerializeField] private string menuSceneName = "Menu";  // cena carregada pelo Enter na tela de fim

    // Inimigos ainda vivos nesta cena
    private List<GameObject> aliveEnemies = new List<GameObject>();

    private bool roomCleared;        // o último inimigo já morreu
    private bool playerDead;         // o jogador já morreu
    private float deathScreenTime;   // momento (em tempo real) em que a tela de morte deve aparecer
    private bool deathScreenShown;   // a tela de morte já apareceu (R passa a funcionar)
    private bool levelFinished;      // a tela de fim já apareceu (Enter passa a funcionar)

    private void OnEnable()
    {
        GameEvents.PlayerDied += OnPlayerDied;
        GameEvents.EnemyDied += OnEnemyDied;
        GameEvents.PlayerReachedCar += OnPlayerReachedCar;
    }

    private void OnDisable()
    {
        GameEvents.PlayerDied -= OnPlayerDied;
        GameEvents.EnemyDied -= OnEnemyDied;
        GameEvents.PlayerReachedCar -= OnPlayerReachedCar;
    }

    private void Start()
    {
        // As telas e o aviso começam escondidos
        SetObjectActive(deathScreen, false);
        SetObjectActive(roomClearedMessage, false);
        SetObjectActive(endScreen, false);

        // Guarda todos os inimigos que estão na cena no começo
        aliveEnemies.AddRange(GameObject.FindGameObjectsWithTag(Names.EnemyTag));
    }

    private void Update()
    {
        // Mostra a tela de morte quando o tempo de espera acabar
        if (playerDead && !deathScreenShown && Time.unscaledTime >= deathScreenTime)
        {
            SetObjectActive(deathScreen, true);
            deathScreenShown = true;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        // Tela de morte: R recarrega a cena atual (a sala volta ao começo, com um Player novo)
        if (deathScreenShown && keyboard.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Tela de fim: Enter (o do teclado principal ou o do teclado numérico) volta ao menu
        if (levelFinished && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
        {
            SceneManager.LoadScene(menuSceneName);
        }
    }

    private void OnEnemyDied(GameObject enemy)
    {
        aliveEnemies.Remove(enemy);

        // Sala limpa: só acontece uma vez, quando não sobra nenhum inimigo vivo
        if (!roomCleared && aliveEnemies.Count == 0)
        {
            roomCleared = true;
            SetObjectActive(exitBlock, false);
            SetObjectActive(roomClearedMessage, true);
            GameEvents.RaiseRoomCleared();
        }
    }

    private void OnPlayerDied()
    {
        // Só reage à primeira morte
        if (playerDead)
        {
            return;
        }

        playerDead = true;
        // Tempo real (unscaled): continua contando mesmo se alguém mexer no Time.timeScale
        deathScreenTime = Time.unscaledTime + deathScreenDelay;
    }

    private void OnPlayerReachedCar()
    {
        // Só vale com a sala limpa, o jogador vivo e uma vez só
        if (!roomCleared || playerDead || levelFinished)
        {
            return;
        }

        levelFinished = true;
        SetObjectActive(roomClearedMessage, false);
        SetObjectActive(endScreen, true);
    }

    // Ativa ou desativa um objeto, ignorando campos vazios no Inspector (evita erro na cena de teste)
    private void SetObjectActive(GameObject target, bool active)
    {
        if (target != null)
        {
            target.SetActive(active);
        }
    }
}
