using UnityEngine;

public class Patroller : MonoBehaviour
{
    [SerializeField] private Transform[] _waypoints;
    private bool _isPatrolling = true;
    private int _currentWaypoint = 0;
    private float _tolerance = 0.1f;

    public Vector2 TargetWaypoint { get { return _targetWaypoint; } }

    private Vector2 _targetWaypoint => _waypoints[_currentWaypoint].position;

    private void Update()
    {
        if (_isPatrolling)
        {
            if (Vector2.Distance(transform.position, _targetWaypoint) < _tolerance)
            {
                _currentWaypoint = (_currentWaypoint + 1) % _waypoints.Length;
            }
        }
    }
}