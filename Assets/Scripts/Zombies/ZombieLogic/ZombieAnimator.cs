using UnityEngine;

public class ZombieAnimator : MonoBehaviour
{
    [SerializeField] private Animator anim;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int TakeDamageHash = Animator.StringToHash("TakeDamage");
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

    private ZombieState state;
    private ZombieEvents events;

    private void Awake() => enabled = false;

    public void Initialize(ZombieState playerState, ZombieEvents playerEvents)
    {
        state = playerState;
        events = playerEvents;

        events.OnDamageReceived += TakeDamageAnimation;
        events.OnDied += DeathAnimation;

        enabled = true;
    }

    private void Update()
    {
        anim.SetFloat(SpeedHash, state.currentMoveSpeed);
    }

    private void TakeDamageAnimation()
    {
        anim.SetTrigger(TakeDamageHash);
    }

    private void DeathAnimation()
    {
        anim.SetBool(IsDeadHash, true);
    }
}
