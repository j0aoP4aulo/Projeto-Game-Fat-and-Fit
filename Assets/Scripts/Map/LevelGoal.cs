using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Marca o fim do level. Ao ser tocado pelo jogador COM a chave, para o cronômetro,
/// calcula a pontuação e trava o personagem. Sem a chave, mostra um aviso e nada acontece.
///
/// Como usar:
/// 1. Adicione a um objeto com Collider2D marcado como "Is Trigger".
/// 2. (Opcional) Arraste um TextMeshPro da Canvas para "Locked Message": ele aparece por alguns
///    segundos quando o jogador chega sem a chave.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LevelGoal : MonoBehaviour
{
    [Header("Aviso (opcional)")]
    [SerializeField] private TMP_Text lockedMessage;
    [SerializeField] private string lockedText = "Você precisa pegar a chave!";
    [SerializeField] private float messageDuration = 2f;

    private Coroutine hideRoutine;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Awake()
    {
        if (lockedMessage != null)
            lockedMessage.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerMovement2D player)) return;

        // Sem a chave, o level não termina
        if (player.TryGetComponent(out PlayerKeys keys) && !keys.HasAllKeys)
        {
            ShowLockedMessage();
            return;
        }

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.FinishLevel();

        player.Freeze();
    }

    private void ShowLockedMessage()
    {
        if (lockedMessage == null) return;

        lockedMessage.text = lockedText;
        lockedMessage.gameObject.SetActive(true);

        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        hideRoutine = StartCoroutine(HideMessageAfterDelay());
    }

    private IEnumerator HideMessageAfterDelay()
    {
        yield return new WaitForSeconds(messageDuration);
        lockedMessage.gameObject.SetActive(false);
        hideRoutine = null;
    }
}
