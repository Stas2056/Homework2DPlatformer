using UnityEngine;
using static Constants;

public class InputReader : MonoBehaviour
{
    

    private bool _isJump;

    public float Direction { get; private set; }

    private void Update()
    {
        Direction = Input.GetAxis(InputReaderParams.Horizontal);

        if (Input.GetKeyDown(InputReaderParams.W))
            _isJump = true;
    }

    public bool GetIsJump() => GetBoolAsTrigger(ref _isJump);

    private bool GetBoolAsTrigger(ref bool value)
    {
        bool localValue = value;
        value = false;
        return localValue;
    }
}