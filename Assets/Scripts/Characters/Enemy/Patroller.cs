using System;
using UnityEngine;

public class Patroller : MonoBehaviour
{
    [SerializeField] private Transform[] _waypoints;
    [SerializeField] private float _speed = 10;

    public event Action<Transform> NewTarget;

    private bool _isPatrolling = true;
    private int _currentWaypoint = 0;

    private void Update()
    {
        if (_isPatrolling)
        {

            if (transform.position == _waypoints[_currentWaypoint].position)
            {
                _currentWaypoint = (_currentWaypoint + 1) % _waypoints.Length;
            }

            transform.position = Vector3.MoveTowards(transform.position,
                                                     _waypoints[_currentWaypoint].position, _speed * Time.deltaTime);
        }
    }
}