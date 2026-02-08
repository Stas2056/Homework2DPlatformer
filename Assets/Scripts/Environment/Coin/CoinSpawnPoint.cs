using UnityEngine;

public class CoinSpawnPoint : MonoBehaviour
{
    [SerializeField] private Coin _prefab;

    private bool _hasCoin = false;

    public void Spawn()
    {
        if (_hasCoin == false)
        {
            Coin coin = Instantiate(_prefab, transform.position, Quaternion.identity);
            coin.Collected += DestroyCoin;
            _hasCoin = true;
        }
    }

    private void DestroyCoin(Coin coin)
    {
        coin.Collected -= DestroyCoin;
        Destroy(coin.gameObject);
        _hasCoin = false;
    }
}