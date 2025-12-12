using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Follower _follover;

    public void Init(Transform target)
    {
        _follover.Init(target);
    }
}