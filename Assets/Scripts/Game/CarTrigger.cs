using UnityEngine;

// Gatilho do carro na entrada da fase. Quando o jogador entra, avisa o jogo.
// Avisa a cada entrada: quem decide se vale (sala limpa, jogador vivo, uma vez só) é o GameManager.
// Precisa de um Collider2D com "Is Trigger" marcado no mesmo objeto.
public class CarTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(Names.PlayerTag))
        {
            GameEvents.RaisePlayerReachedCar();
        }
    }
}
