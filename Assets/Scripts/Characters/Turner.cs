using UnityEngine;

public class Turner : MonoBehaviour
{
    private bool _isRight;
    private bool _isLeft;
    private Quaternion _rotationRight = Quaternion.Euler(0f, 0f, 0f);
    private Quaternion _rotationLeft = Quaternion.Euler(0f, 180f, 0f);

    private void Start()
    {
        _isRight = true;
        _isLeft = false;
    }

    public void CheckTurn(float _direction)
    {
        Debug.Log("check");
        if (_direction > 0 && _isLeft || _direction < 0 && _isRight)
        {
        Debug.Log("turn");
            Turn();
        }
    }

    private void Turn()
    {
        if (_isRight)
        {
            Debug.Log("turn right");
            _isRight = false;
            _isLeft = true;
            transform.rotation = _rotationLeft;
        }
        else
        {
            Debug.Log("turn left");
            _isRight = true;
            _isLeft = false;
            transform.rotation = _rotationRight;
        }
    }
}