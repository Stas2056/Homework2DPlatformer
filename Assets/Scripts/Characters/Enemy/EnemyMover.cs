using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    [SerializeField] private float _speed = 10;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Turner _turner;

    public void Move(Vector2 target)
    {
        float direction = target.x - transform.position.x;
        _turner.CheckTurn(direction);
        transform.position = Vector2.MoveTowards(transform.position, target, _speed * Time.deltaTime);
    }
}