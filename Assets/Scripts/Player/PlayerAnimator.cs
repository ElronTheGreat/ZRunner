using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator anim;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int InvulnerabilityHash = Animator.StringToHash("Invulnerability");
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

    private PlayerState state;
    private PlayerEvents events;

    public void Initialize(PlayerState playerState, PlayerEvents playerEvents)
    {
        state = playerState;
        events = playerEvents;

        events.OnInvulnerabilityGraceChange += UpdateInvulnerabilityGraceSources;
        events.OnDied += DeathAnimation;
    }

    private void Update()
    {
        anim.SetFloat(SpeedHash, state.currentMoveSpeed);
    }

    private void UpdateInvulnerabilityGraceSources()
    {
        anim.SetBool(InvulnerabilityHash, state.invulnerabilitySources > 0);
    }

    private void DeathAnimation()
    {
        anim.SetBool(IsDeadHash, true);
    }
}
