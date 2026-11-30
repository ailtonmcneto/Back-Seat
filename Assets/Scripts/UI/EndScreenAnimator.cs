using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Anima a tela de fim: a chuva cai, o carro parado arranca e sai pela direita,
// e depois as frases aparecem uma de cada vez, com o aviso do Enter piscando no fim.
public class EndScreenAnimator : MonoBehaviour
{
    [SerializeField] private RawImage rain;                                  // chuva (repete nas bordas)
    [SerializeField] private Vector2 rainSpeed = new Vector2(0.15f, 1.2f);   // quanto a chuva anda por segundo
    [SerializeField] private RectTransform car;                              // carro da tela de fim
    [SerializeField] private float carStartX = -10f;                         // posição X do carro parado
    [SerializeField] private float carWait = 1f;                             // segundos parado antes de arrancar
    [SerializeField] private float carAcceleration = 900f;                   // aceleração do carro
    [SerializeField] private float carExitX = 1300f;                         // posição X em que já saiu da tela
    [SerializeField] private CanvasGroup[] lines;                            // frases, na ordem em que aparecem
    [SerializeField] private CanvasGroup prompt;                             // "[ENTER] VOLTAR AO MENU"
    [SerializeField] private float lineFade = 0.8f;                          // segundos para cada frase aparecer
    [SerializeField] private float lineGap = 0.4f;                           // pausa entre uma frase e outra

    // Roda toda vez que o GameManager liga a tela de fim
    private void OnEnable()
    {
        if (car != null) car.anchoredPosition = new Vector2(carStartX, car.anchoredPosition.y);
        if (lines != null)
        {
            foreach (CanvasGroup line in lines)
            {
                if (line != null) line.alpha = 0f;
            }
        }
        if (prompt != null) prompt.alpha = 0f;
        StartCoroutine(Play());
    }

    private void Update()
    {
        // A chuva "cai" deslizando a parte da imagem que aparece
        if (rain != null)
        {
            Rect area = rain.uvRect;
            area.x += rainSpeed.x * Time.unscaledDeltaTime;
            area.y += rainSpeed.y * Time.unscaledDeltaTime;
            rain.uvRect = area;
        }
    }

    private IEnumerator Play()
    {
        yield return new WaitForSecondsRealtime(carWait);

        // O carro arranca e acelera até sair da tela
        float speed = 0f;
        while (car != null && car.anchoredPosition.x < carExitX)
        {
            speed += carAcceleration * Time.unscaledDeltaTime;
            car.anchoredPosition += new Vector2(speed * Time.unscaledDeltaTime, 0f);
            yield return null;
        }

        // As frases aparecem uma de cada vez
        if (lines != null)
        {
            foreach (CanvasGroup line in lines)
            {
                yield return Fade(line, lineFade);
                yield return new WaitForSecondsRealtime(lineGap);
            }
        }

        // O aviso do Enter aparece e fica piscando de leve
        yield return Fade(prompt, lineFade);
        while (prompt != null)
        {
            prompt.alpha = 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 2f));
            yield return null;
        }
    }

    private IEnumerator Fade(CanvasGroup group, float duration)
    {
        float time = 0f;
        while (group != null && time < duration)
        {
            time += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(time / duration);
            yield return null;
        }
    }
}
