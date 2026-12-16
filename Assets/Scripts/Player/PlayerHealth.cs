using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private PlayerState state;
    private PlayerEvents events;

    public void Initialize(PlayerState playerState, PlayerEvents playerEvents)
    {
        state = playerState;
        events = playerEvents;
    }

    public void TakeDamage(Object source)
    {
        if (state.invulnerabilitySources > 0)
            return;

        state.health--;
        events.RaiseOnLivesChanged(state.health);

        GrantInvulnerabilityGrace(state.invulnerabilityGraceTime);

        if (state.health <= 0)
            Die();
    }

    private void Die()
    {
        state.isDead = true;
        events.RaiseOnDied();
    }

    public void Heal()
    {
        if(state.health < state.maxHealth)
            state.health++;

        events.RaiseOnLivesChanged(state.health);
    }

    private void GrantInvulnerabilityGrace(float duration)
    {
        state.invulnerabilitySources++;
        events.RaiseOnInvulnerabilityGraceChange();

        StartCoroutine(ReleaseAfter(state.invulnerabilityGraceTime));
    }

    private IEnumerator ReleaseAfter(float t)
    {
        yield return new WaitForSeconds(t);
        state.invulnerabilitySources--;
        events.RaiseOnInvulnerabilityGraceChange();
    }
}
