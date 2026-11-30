using System.Collections;
using UnityEngine;

// Sons da cena Main. Um por cena (os outros scripts acham ele por GameAudio.Instance).
// Escuta os eventos do jogo: inimigo morto (corpo caindo), jogador morto (bastão + corpo),
// sala limpa (som especial) e chegada ao carro (partida do carro + música do fim).
// O jogador chama PlayFootstep e PlayAttack direto.
public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance { get; private set; }

    [SerializeField] private AudioSource sfx;          // efeitos (vários ao mesmo tempo)
    [SerializeField] private AudioSource music;        // trilha da sala e depois música do fim (em loop)

    [Header("Trilha da sala")]
    [SerializeField] private AudioClip gameplayMusic;  // suspense enquanto a sala tem inimigos
    [SerializeField] private float gameplayFadeOut = 1.5f;  // some aos poucos quando a sala fica limpa

    [Header("Jogador")]
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private float footstepVolume = 0.35f;
    [SerializeField] private AudioClip punchSwing;
    [SerializeField] private AudioClip punchHit;
    [SerializeField] private AudioClip batSwing;
    [SerializeField] private AudioClip batHit;

    [Header("Eventos")]
    [SerializeField] private AudioClip bodyFall;
    [SerializeField] private float bodyFallDelay = 0.15f;  // o corpo cai logo depois do golpe
    [SerializeField] private AudioClip roomCleared;
    [SerializeField] private AudioClip carStart;
    [SerializeField] private float carStartDelay = 0.5f;   // casa com a espera do carro na tela de fim
    [SerializeField] private AudioClip endMusic;
    [SerializeField] private float endMusicDelay = 2.5f;

    private int stepIndex;
    private bool cleared;
    private bool playerDead;
    private bool finished;
    private float musicVolume;       // volume original da fonte de música
    private Coroutine musicFade;

    private void Awake()
    {
        Instance = this;
        if (music != null) musicVolume = music.volume;
    }

    // A trilha de suspense começa junto com a sala
    private void Start()
    {
        if (music != null && gameplayMusic != null)
        {
            music.clip = gameplayMusic;
            music.loop = true;
            music.Play();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnEnable()
    {
        GameEvents.EnemyDied += OnEnemyDied;
        GameEvents.PlayerDied += OnPlayerDied;
        GameEvents.RoomCleared += OnRoomCleared;
        GameEvents.PlayerReachedCar += OnPlayerReachedCar;
    }

    private void OnDisable()
    {
        GameEvents.EnemyDied -= OnEnemyDied;
        GameEvents.PlayerDied -= OnPlayerDied;
        GameEvents.RoomCleared -= OnRoomCleared;
        GameEvents.PlayerReachedCar -= OnPlayerReachedCar;
    }

    // Um passo (alterna entre os sons de passo para não ficar repetitivo)
    public void PlayFootstep()
    {
        if (footsteps == null || footsteps.Length == 0) return;
        stepIndex = (stepIndex + 1) % footsteps.Length;
        Play(footsteps[stepIndex], footstepVolume);
    }

    // Golpe do jogador: pancada se acertou alguém, só o vento do golpe se errou
    public void PlayAttack(bool withBat, bool hit)
    {
        if (withBat) Play(hit ? batHit : batSwing, 1f);
        else Play(hit ? punchHit : punchSwing, 1f);
    }

    private void OnEnemyDied(GameObject enemy)
    {
        StartCoroutine(PlayLater(bodyFall, bodyFallDelay, 0.9f));
    }

    private void OnPlayerDied()
    {
        if (playerDead) return;
        playerDead = true;
        Play(batHit, 1f);   // os inimigos matam com o bastão
        StartCoroutine(PlayLater(bodyFall, bodyFallDelay, 0.9f));
    }

    private void OnRoomCleared()
    {
        cleared = true;
        Play(roomCleared, 1f);
        if (music != null) musicFade = StartCoroutine(FadeOutMusic());   // volta ao carro em silêncio
    }

    private void OnPlayerReachedCar()
    {
        // Mesma regra do GameManager: sala limpa, jogador vivo, uma vez só
        if (!cleared || playerDead || finished) return;
        finished = true;
        StartCoroutine(PlayLater(carStart, carStartDelay, 1f));
        if (musicFade != null) StopCoroutine(musicFade);
        if (music != null && endMusic != null)
        {
            music.Stop();
            music.volume = musicVolume;
            music.clip = endMusic;
            music.loop = true;
            music.PlayDelayed(endMusicDelay);
        }
    }

    private IEnumerator FadeOutMusic()
    {
        float time = 0f;
        while (time < gameplayFadeOut)
        {
            time += Time.unscaledDeltaTime;
            music.volume = musicVolume * (1f - Mathf.Clamp01(time / gameplayFadeOut));
            yield return null;
        }
        music.Stop();
        music.volume = musicVolume;
        musicFade = null;
    }

    private IEnumerator PlayLater(AudioClip clip, float delay, float volume)
    {
        yield return new WaitForSecondsRealtime(delay);
        Play(clip, volume);
    }

    private void Play(AudioClip clip, float volume)
    {
        if (sfx != null && clip != null) sfx.PlayOneShot(clip, volume);
    }
}
