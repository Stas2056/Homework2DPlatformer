using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Player : MonoBehaviour
{
    [SerializeField] private GroundDetector _groundDetector;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Mover _mover;
    private CharacterAnimator _characterAnimator;

    private void Start()
    {
        Animator animator = GetComponent<Animator>();
        _characterAnimator = new CharacterAnimator(animator);
    }

    private void FixedUpdate()
    {
        if (_inputReader.Direction != 0)
        {
            _mover.Move(_inputReader.Direction);
            _characterAnimator.PlayRunAnimation();
        }

        if (_inputReader.GetIsJump() && _groundDetector.IsGround)
        {
            _mover.Jump();
            _characterAnimator.PlayJumpAnimation();
        }

        if (_inputReader.Direction == 0)
        {
            _characterAnimator.PlayIdleAnimation();
        }
    }
}