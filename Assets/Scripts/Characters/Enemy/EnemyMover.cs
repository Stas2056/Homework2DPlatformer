using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    [SerializeField] private float _speed = 10;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Turner _turner;

    public void Move(Vector2 target)
    {
        Vector2 direction = (target - (Vector2)transform.position);
        _turner.CheckTurn(direction.x);
        transform.position = Vector2.MoveTowards(transform.position, target, _speed * Time.deltaTime);
    }
}