using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    private int _groundCounter;

    public bool IsGround => _groundCounter > 0;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Ground>(out _))
            _groundCounter++;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Ground>(out _))
            _groundCounter--;
    }
}

public class CoinCollector : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // if (collision.gameObject.TryGetComponent<Coin>(out _))
        //IsGround = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        //if (collision.gameObject.TryGetComponent<Coin>(out _))
        //IsGround = false;
    }
}