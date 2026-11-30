using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Cena de abertura (cena Intro, entre o Menu e a Main).
// Sequência: a tela clareia, o carro da família chega e para no sinal, o sedã chega
// e para ao lado, clarões dos tiros, o sedã vai embora e o banco de trás fica vazio.
// A tela escurece, o texto de abertura aparece em blocos e o Enter carrega a Main.
// Enter ou Esc a qualquer momento pula direto para a Main.
public class IntroCutscene : MonoBehaviour
{
    [Header("Cenário")]
    [SerializeField] private RawImage rain;                                  // chuva (repete nas bordas)
    [SerializeField] private Vector2 rainSpeed = new Vector2(0.15f, 1.2f);   // quanto a chuva anda por segundo
    [SerializeField] private RectTransform stage;                            // agrupa cenário e carros (treme nos tiros)

    [Header("Carro da família")]
    [SerializeField] private RectTransform familyCar;
    [SerializeField] private Image familyCarImage;
    [SerializeField] private Sprite emptySeatSprite;                         // mesmo carro, banco de trás vazio
    [SerializeField] private float familyStartX = -1250f;                    // começa fora da tela, à esquerda
    [SerializeField] private float familyStopX = -200f;                      // para no sinal
    [SerializeField] private float familyDriveTime = 3f;                     // segundos até parar

    [Header("Sedã")]
    [SerializeField] private RectTransform sedan;
    [SerializeField] private float sedanStartX = -1300f;
    [SerializeField] private float sedanStopX = -170f;
    [SerializeField] private float sedanDriveTime = 2f;
    [SerializeField] private float sedanAcceleration = 1800f;                // ao ir embora
    [SerializeField] private float exitX = 1400f;                            // X em que já saiu da tela

    [Header("Tiros")]
    [SerializeField] private GameObject[] flashes;                           // clarões nas janelas do sedã
    [SerializeField] private Image whiteFlash;                               // tela branca rápida a cada tiro
    [SerializeField] private float shootTime = 1.8f;                         // duração dos tiros
    [SerializeField] private float shotInterval = 0.12f;                     // tempo entre um clarão e outro
    [SerializeField] private float shakeAmount = 8f;                         // tremor em pixels

    [Header("Texto")]
    [SerializeField] private GameObject textPanel;                           // fundo preto com as frases
    [SerializeField] private CanvasGroup firstPage;                          // agrupa os blocos da primeira página
    [SerializeField] private CanvasGroup[] blocks;                           // blocos de frases, na ordem
    [SerializeField] private CanvasGroup[] finalBlocks;                      // última página ("AGORA É A MINHA VEZ.")
    [SerializeField] private float pageHold = 2f;                            // segundos com a primeira página completa
    [SerializeField] private CanvasGroup prompt;                             // "[ENTER] CONTINUAR"
    [SerializeField] private CanvasGroup skipHint;                           // "[ENTER] PULAR"
    [SerializeField] private float blockFade = 0.8f;
    [SerializeField] private float blockGap = 0.9f;

    [Header("Som")]
    [SerializeField] private AudioSource music;                              // trilha (troca no meio)
    [SerializeField] private AudioSource rainSource;                         // chuva em loop
    [SerializeField] private AudioSource sfx;                                // efeitos
    [SerializeField] private AudioClip tensionMusic;                         // antes dos tiros
    [SerializeField] private AudioClip textMusic;                            // piano do texto
    [SerializeField] private AudioClip carArriveClip;
    [SerializeField] private AudioClip sedanArriveClip;
    [SerializeField] private AudioClip gunshotClip;
    [SerializeField] private float gunshotVolume = 0.6f;
    [SerializeField] private AudioClip carLeaveClip;

    [Header("Transição")]
    [SerializeField] private Image fade;                                     // preto por cima de tudo
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private string nextSceneName = "Main";

    private bool leaving;        // já está carregando a Main (evita carregar duas vezes)
    private bool waitingEnter;   // o texto terminou e o "[ENTER] CONTINUAR" está na tela

    private void Start()
    {
        // Estado inicial: tudo escuro, carros fora da tela, clarões e texto escondidos
        SetAlpha(fade, 1f);
        SetAlpha(whiteFlash, 0f);
        SetX(familyCar, familyStartX);
        SetX(sedan, sedanStartX);
        SetFlashes(-1);
        if (textPanel != null) textPanel.SetActive(false);
        if (blocks != null)
        {
            foreach (CanvasGroup block in blocks)
            {
                if (block != null) block.alpha = 0f;
            }
        }
        if (finalBlocks != null)
        {
            foreach (CanvasGroup block in finalBlocks)
            {
                if (block != null) block.alpha = 0f;
            }
        }
        if (firstPage != null) firstPage.alpha = 1f;
        if (prompt != null) prompt.alpha = 0f;
        if (skipHint != null) skipHint.alpha = 1f;

        PlayMusic(tensionMusic);
        StartCoroutine(Play());
    }

    private void Update()
    {
        // A chuva "cai" deslizando a parte da imagem que aparece
        if (rain != null)
        {
            Rect area = rain.uvRect;
            area.x += rainSpeed.x * Time.deltaTime;
            area.y += rainSpeed.y * Time.deltaTime;
            rain.uvRect = area;
        }

        // Enter ou Esc: pula a cena (ou continua, se o texto já terminou)
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || leaving)
        {
            return;
        }
        if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame
            || keyboard.escapeKey.wasPressedThisFrame)
        {
            StopAllCoroutines();
            StartCoroutine(Leave());
        }
    }

    private IEnumerator Play()
    {
        // 1. A tela clareia enquanto o carro da família chega e para no sinal
        StartCoroutine(FadeImage(fade, 1f, 0f, fadeDuration));
        PlaySfx(carArriveClip, 1f);
        yield return Drive(familyCar, familyStartX, familyStopX, familyDriveTime);
        yield return new WaitForSeconds(1f);

        // 2. O sedã chega e para ao lado
        PlaySfx(sedanArriveClip, 1f);
        yield return Drive(sedan, sedanStartX, sedanStopX, sedanDriveTime);
        yield return new WaitForSeconds(0.6f);

        // 3. Tiros: clarões alternando nas janelas, tela pisca e treme
        if (music != null) music.Stop();   // silêncio: só a chuva e os tiros
        Vector2 stageStart = stage != null ? stage.anchoredPosition : Vector2.zero;
        float time = 0f;
        int last = -1;
        while (time < shootTime)
        {
            int index = flashes != null && flashes.Length > 0 ? Random.Range(0, flashes.Length) : -1;
            if (index >= 0 && index == last && flashes.Length > 1) index = (index + 1) % flashes.Length;
            last = index;

            SetFlashes(index);
            SetAlpha(whiteFlash, 0.35f);
            PlaySfx(gunshotClip, gunshotVolume);
            if (stage != null) stage.anchoredPosition = stageStart + Random.insideUnitCircle * shakeAmount;
            yield return new WaitForSeconds(shotInterval * 0.5f);

            SetFlashes(-1);
            SetAlpha(whiteFlash, 0f);
            if (stage != null) stage.anchoredPosition = stageStart;
            yield return new WaitForSeconds(shotInterval * 0.5f);
            time += shotInterval;
        }

        // 4. O banco de trás fica vazio e o sedã vai embora
        if (familyCarImage != null && emptySeatSprite != null) familyCarImage.sprite = emptySeatSprite;
        yield return new WaitForSeconds(0.5f);
        PlaySfx(carLeaveClip, 1f);
        float speed = 0f;
        while (sedan != null && sedan.anchoredPosition.x < exitX)
        {
            speed += sedanAcceleration * Time.deltaTime;
            sedan.anchoredPosition += new Vector2(speed * Time.deltaTime, 0f);
            yield return null;
        }
        yield return new WaitForSeconds(2f);

        // 5. Escurece e troca para o texto (o fundo do texto já é preto)
        yield return FadeImage(fade, 0f, 1f, fadeDuration);
        if (stage != null) stage.gameObject.SetActive(false);
        if (textPanel != null) textPanel.SetActive(true);
        SetAlpha(fade, 0f);
        PlayMusic(textMusic);
        yield return new WaitForSeconds(0.5f);

        // 6. Blocos de texto aparecem um de cada vez
        if (blocks != null)
        {
            foreach (CanvasGroup block in blocks)
            {
                yield return FadeGroup(block, blockFade);
                yield return new WaitForSeconds(blockGap);
            }
        }

        // 7. A primeira página some e a última aparece
        yield return new WaitForSeconds(pageHold);
        yield return FadeGroupOut(firstPage, blockFade);
        yield return new WaitForSeconds(0.6f);
        if (finalBlocks != null)
        {
            foreach (CanvasGroup block in finalBlocks)
            {
                yield return FadeGroup(block, blockFade);
                yield return new WaitForSeconds(blockGap);
            }
        }

        // 8. "[ENTER] CONTINUAR" aparece e pisca de leve até o jogador apertar
        if (skipHint != null) skipHint.alpha = 0f;
        yield return FadeGroup(prompt, blockFade);
        waitingEnter = true;
        while (prompt != null)
        {
            prompt.alpha = 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(Time.time * 2f));
            yield return null;
        }
    }

    // Escurece rápido e carrega a Main
    private IEnumerator Leave()
    {
        leaving = true;
        float current = fade != null ? fade.color.a : 1f;
        float duration = waitingEnter ? 0.6f : 0.4f;
        StartCoroutine(FadeAudio(duration));
        yield return FadeImage(fade, current, 1f, duration);
        SceneManager.LoadScene(nextSceneName);
    }

    // Leva o carro de "from" até "to", desacelerando no fim (como quem freia)
    private IEnumerator Drive(RectTransform car, float from, float to, float duration)
    {
        float time = 0f;
        while (car != null && time < duration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);
            float eased = 1f - (1f - t) * (1f - t);   // rápido no começo, devagar no fim
            SetX(car, Mathf.Lerp(from, to, eased));
            yield return null;
        }
        SetX(car, to);
    }

    private IEnumerator FadeImage(Image image, float from, float to, float duration)
    {
        float time = 0f;
        while (image != null && time < duration)
        {
            time += Time.deltaTime;
            SetAlpha(image, Mathf.Lerp(from, to, Mathf.Clamp01(time / duration)));
            yield return null;
        }
        SetAlpha(image, to);
    }

    private IEnumerator FadeGroup(CanvasGroup group, float duration)
    {
        float time = 0f;
        while (group != null && time < duration)
        {
            time += Time.deltaTime;
            group.alpha = Mathf.Clamp01(time / duration);
            yield return null;
        }
        if (group != null) group.alpha = 1f;
    }

    private IEnumerator FadeGroupOut(CanvasGroup group, float duration)
    {
        float time = 0f;
        while (group != null && time < duration)
        {
            time += Time.deltaTime;
            group.alpha = 1f - Mathf.Clamp01(time / duration);
            yield return null;
        }
        if (group != null) group.alpha = 0f;
    }

    private void PlayMusic(AudioClip clip)
    {
        if (music == null || clip == null) return;
        music.clip = clip;
        music.loop = true;
        music.Play();
    }

    private void PlaySfx(AudioClip clip, float volume)
    {
        if (sfx != null && clip != null) sfx.PlayOneShot(clip, volume);
    }

    // Abaixa música, chuva e efeitos juntos com o escurecer da saída
    private IEnumerator FadeAudio(float duration)
    {
        AudioSource[] sources = { music, rainSource, sfx };
        float[] start = new float[sources.Length];
        for (int i = 0; i < sources.Length; i++) start[i] = sources[i] != null ? sources[i].volume : 0f;
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            float k = 1f - Mathf.Clamp01(time / duration);
            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i] != null) sources[i].volume = start[i] * k;
            }
            yield return null;
        }
    }

    // Liga só o clarão de número "index" (-1 desliga todos)
    private void SetFlashes(int index)
    {
        if (flashes == null) return;
        for (int i = 0; i < flashes.Length; i++)
        {
            if (flashes[i] != null) flashes[i].SetActive(i == index);
        }
    }

    private static void SetAlpha(Image image, float alpha)
    {
        if (image == null) return;
        Color c = image.color;
        c.a = alpha;
        image.color = c;
    }

    private static void SetX(RectTransform rt, float x)
    {
        if (rt != null) rt.anchoredPosition = new Vector2(x, rt.anchoredPosition.y);
    }
}
