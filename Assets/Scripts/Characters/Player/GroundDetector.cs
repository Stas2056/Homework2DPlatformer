using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    public bool IsGround { get; private set; }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Ground>(out _))
            IsGround = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Ground>(out _))
            IsGround = false;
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