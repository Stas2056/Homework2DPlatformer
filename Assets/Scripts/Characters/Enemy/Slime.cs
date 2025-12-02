using UnityEngine;

public class Slime : MonoBehaviour
{
    [SerializeField] private Patroller _patroller;
    [SerializeField] private EnemyMover _mover;
    private bool _isPatrolling = true;

    private void FixedUpdate()
    {
        if (_isPatrolling)
        {
            _mover.Move(_patroller.TargetWaypoint);
        }
    }
}