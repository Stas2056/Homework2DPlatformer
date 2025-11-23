using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private const string Horizontal = nameof(Horizontal);
    private const string Vertical = nameof(Vertical);

    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jumpPower;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Turner _turner;

    private void Update()
    {
        Move();
        Jump();
    }

    private void Move()
    {
        float direction = Input.GetAxis(Horizontal);
        _turner.CheckTurn(direction);
        float distance = Mathf.Abs(direction) * _moveSpeed * Time.deltaTime;
        transform.Translate(distance * Vector2.right);
    }

    private void Jump()
    {
        float direction = Input.GetAxis(Vertical);

        if (direction > 0 && _rigidbody.velocity.y == 0)
        {
            _rigidbody.velocity = Vector2.up * _jumpPower; //addforce
        }
    }
}