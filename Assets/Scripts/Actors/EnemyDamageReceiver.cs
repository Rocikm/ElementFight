using UnityEngine;

public class EnemyDamageReceiver : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyController enemyBlock;
    [SerializeField] private Fighter fighter;

    [Header("Block Settings")]
    [SerializeField] private float blockStaminaCost = 10f;

    [Header("Block Feedback")]
    [SerializeField] private ParticleSystem blockParticles;
    [SerializeField] private AudioClip blockAudio;

    private AudioManager audioManager;
    private EffectManager effectManager;

    private void Awake()
    {
        audioManager = GameManager.Instance.audioManager;
        effectManager = GameManager.Instance.effectManager;
    }

    public void TakeDamage(ElementData elementData)
    {
        if (elementData == null || fighter == null)
            return;

        if (ShouldBlock(elementData))
        {
            OnBlocked(elementData);
            return;
        }

        fighter.TakeDamage(elementData);
    }

    private bool ShouldBlock(ElementData elementData)
    {
        if (enemyBlock == null || !enemyBlock.IsBlocking)
            return false;

        return fighter.TryUseStamina(blockStaminaCost);
    }

    private void OnBlocked(ElementData elementData)
    {
        if (blockAudio != null)
        {
            audioManager.PlaySoundAtPosition(blockAudio, transform.position);
        }

        if (blockParticles != null)
        {
            effectManager.Play(blockParticles, transform.position,
                Quaternion.identity, new EffectOptions());
        }
    }
}