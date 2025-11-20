using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAnimatonAssist : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Rigidbody2D _rigidbody;

    void Update()
    {
        _animator.SetFloat("horizontalSpeed", Input.GetAxis("Horizontal"));
        _animator.SetFloat("verticalSpeed", _rigidbody.velocity.y);    
    }
}