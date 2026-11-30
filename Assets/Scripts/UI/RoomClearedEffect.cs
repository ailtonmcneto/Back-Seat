using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Efeito do aviso "SALA LIMPA": quando o aviso aparece, a tela dá um clarão branco,
// a faixa entra crescendo e depois fica pulsando de leve.
public class RoomClearedEffect : MonoBehaviour
{
    [SerializeField] private RectTransform banner;       // faixa "SALA LIMPA"
    [SerializeField] private CanvasGroup bannerGroup;    // transparência da faixa
    [SerializeField] private Image flash;                // imagem branca que cobre a tela
    [SerializeField] private float popDuration = 0.3f;   // segundos para a faixa entrar
    [SerializeField] private float flashDuration = 0.4f; // segundos para o clarão sumir
    [SerializeField] private float startScale = 1.6f;    // tamanho inicial da faixa

    // OnEnable roda toda vez que o GameManager liga o aviso
    private void OnEnable()
    {
        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        float time = 0f;
        while (time < popDuration || time < flashDuration)
        {
            time += Time.unscaledDeltaTime;

            // Entrada da faixa: começa grande e transparente, termina no tamanho normal
            float p = Mathf.Clamp01(time / popDuration);
            float ease = 1f - (1f - p) * (1f - p);
            if (banner != null) banner.localScale = Vector3.one * Mathf.Lerp(startScale, 1f, ease);
            if (bannerGroup != null) bannerGroup.alpha = p;

            // Clarão: começa forte e some
            if (flash != null) flash.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.6f, 0f, Mathf.Clamp01(time / flashDuration)));
            yield return null;
        }

        // Depois fica pulsando de leve até o aviso ser desligado
        while (true)
        {
            if (bannerGroup != null) bannerGroup.alpha = 0.85f + 0.15f * Mathf.Sin(Time.unscaledTime * 3f);
            yield return null;
        }
    }
}
