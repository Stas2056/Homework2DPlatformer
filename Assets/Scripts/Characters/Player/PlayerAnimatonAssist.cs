using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAnimatonAssist : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    private Animator _animator;
    private readonly int HorizontalSpeed = Animator.StringToHash(nameof(HorizontalSpeed));
    private readonly int VerticalSpeed = Animator.StringToHash(nameof(VerticalSpeed));

    private void Start()
    {
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _animator.SetFloat(HorizontalSpeed, _rigidbody.velocity.x);
        _animator.SetFloat(VerticalSpeed, _rigidbody.velocity.y);
    }
}