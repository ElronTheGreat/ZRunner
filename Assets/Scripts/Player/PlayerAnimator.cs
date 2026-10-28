using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator anim;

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
        anim.SetFloat("Speed", state.currentMoveSpeed);
    }

    private void UpdateInvulnerabilityGraceSources()
    {
        anim.SetBool("Invulnerability", state.invulnerabilitySources > 0);
    }

    private void DeathAnimation()
    {
        anim.SetBool("IsDead", state.isDead);
    }
}
