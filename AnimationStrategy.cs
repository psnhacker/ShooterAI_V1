using UnityEngine;

public class AnimationStrategy
{
    public void Tick(AIContext ctx)
    {
        if (ctx.Animator == null) return;

        ctx.Animator.SetFloat("Speed", ctx.Agent.velocity.magnitude);
        ctx.Animator.SetBool("IsShooting", ctx.WantToShoot);
        ctx.Animator.SetBool("InCover", ctx.CoverPosition != Vector3.zero);
        ctx.Animator.SetBool("IsDead", ctx.IsDead);

        if (ctx.IsInHitReaction)
        {
            ctx.Animator.SetTrigger("Hit");
        }
    }
}