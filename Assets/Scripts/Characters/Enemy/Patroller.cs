using UnityEngine;

public class Patroller : MonoBehaviour
{
    [SerializeField] private Transform[] _waypoints;
    private int _currentWaypoint = 0;
    private float _tolerance = 0.5f;
    private bool _isPatrolling = true;

    public Vector2 TargetWaypoint { get { return _targetWaypoint; } }

    private Vector2 _targetWaypoint => _waypoints[_currentWaypoint].position;

    private void Update()
    {
        if (_isPatrolling)
        {
            if (((Vector2)transform.position).IsEnoughClose(_targetWaypoint, _tolerance))
            {
                _currentWaypoint = (_currentWaypoint + 1) % _waypoints.Length;
            }
        }
    }
}