using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Anima o menu: a chuva cai sem parar e, ao clicar em Jogar, o carro arranca,
// sai da tela, a tela escurece e a cena do jogo carrega.
public class MenuAnimator : MonoBehaviour
{
    [SerializeField] private RawImage rain;                       // imagem da chuva (repete nas bordas)
    [SerializeField] private Vector2 rainSpeed = new Vector2(0.15f, 1.2f); // quanto a chuva anda por segundo (em telas)
    [SerializeField] private RectTransform car;                   // o carro do menu
    [SerializeField] private float carAcceleration = 1500f;       // aceleração do carro (pixels por segundo ao quadrado)
    [SerializeField] private float carExitX = 1300f;              // posição X em que o carro já saiu da tela
    [SerializeField] private GameObject buttons;                  // objeto que agrupa os botões (some ao clicar)
    [SerializeField] private Image fade;                          // imagem preta que cobre a tela no fim
    [SerializeField] private float fadeDuration = 0.8f;           // segundos para escurecer
    [SerializeField] private string gameSceneName = "Main";       // cena do jogo
    [SerializeField] private GameObject controlsPanel;            // painel de comandos (começa escondido)
    [SerializeField] private AudioSource musicSource;             // música do menu (toca sozinha, em loop)
    [SerializeField] private AudioSource sfxSource;               // efeitos
    [SerializeField] private AudioClip carClip;                   // partida do carro ao clicar em Jogar
    [SerializeField] private float carStartDelay = 0.6f;          // o carro espera a partida antes de andar

    private bool starting;    // já clicou em Jogar (evita clicar duas vezes)

    private void Start()
    {
        // A tela começa clara
        if (fade != null)
        {
            fade.color = new Color(0f, 0f, 0f, 0f);
        }
    }

    private void Update()
    {
        // A chuva "cai": a parte da imagem mostrada desliza um pouco a cada quadro
        if (rain != null)
        {
            Rect area = rain.uvRect;
            area.x += rainSpeed.x * Time.deltaTime;
            area.y += rainSpeed.y * Time.deltaTime;
            rain.uvRect = area;
        }
    }

    // Ligado no OnClick do botão Comandos: mostra o painel e esconde os botões
    public void ShowControls()
    {
        if (controlsPanel != null) controlsPanel.SetActive(true);
        if (buttons != null) buttons.SetActive(false);
    }

    // Ligado no OnClick do botão Voltar do painel
    public void HideControls()
    {
        if (controlsPanel != null) controlsPanel.SetActive(false);
        if (buttons != null) buttons.SetActive(true);
    }

    // Ligado no OnClick do botão Jogar
    public void StartGame()
    {
        if (starting)
        {
            return;
        }

        starting = true;
        StartCoroutine(PlayIntro());
    }

    // Sequência: botões somem, carro acelera até sair da tela, tela escurece, jogo carrega
    private IEnumerator PlayIntro()
    {
        if (buttons != null)
        {
            buttons.SetActive(false);
        }

        // Partida do carro
        if (sfxSource != null && carClip != null)
        {
            sfxSource.PlayOneShot(carClip);
            yield return new WaitForSeconds(carStartDelay);
        }

        // Carro acelera para a direita
        float speed = 0f;
        while (car != null && car.anchoredPosition.x < carExitX)
        {
            speed += carAcceleration * Time.deltaTime;
            car.anchoredPosition += new Vector2(speed * Time.deltaTime, 0f);
            yield return null;
        }

        // Tela escurece aos poucos
        float time = 0f;
        float startVolume = musicSource != null ? musicSource.volume : 0f;
        while (fade != null && time < fadeDuration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / fadeDuration);
            fade.color = new Color(0f, 0f, 0f, t);
            if (musicSource != null) musicSource.volume = startVolume * (1f - t);   // a música abaixa junto
            yield return null;
        }

        SceneManager.LoadScene(gameSceneName);
    }
}
