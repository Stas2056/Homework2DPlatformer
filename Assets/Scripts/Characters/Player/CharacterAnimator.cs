using UnityEngine;

public partial class CharacterAnimator : MonoBehaviour
{
    private Animator _animator;

    public CharacterAnimator(Animator animator) =>
        _animator = animator;


    public void PlayIdleAnimation() =>
        _animator.SetTrigger(Constants.AnimatorParams.Idle);

    public void PlayRunAnimation() =>
        _animator.SetTrigger(Constants.AnimatorParams.Run);

    public void PlayJumpAnimation() =>
        _animator.SetTrigger(Constants.AnimatorParams.Jump);
}