using UnityEngine;

enum State { Patrol, Chase }
public class Slime : MonoBehaviour
{
    [SerializeField] private Patroller _patroller;
    [SerializeField] private EnemyMover _mover;
    private State _currentState;

    private void Start()
    {
        _currentState = State.Patrol;
    }

    private void FixedUpdate()
    {
        switch (_currentState)
        {
            case State.Patrol:
                _mover.Move(_patroller.TargetWaypoint);
                break;

            case State.Chase:
                break;

            default:
                break;
        }
    }
}