using UnityEngine;

public class CoinSpawnPoint : MonoBehaviour
{
    [SerializeField] private Coin _prefab;

    public void Spawn()
    {
        Coin coin = Instantiate(_prefab, transform.position, Quaternion.identity);
        coin.Collected += DestroyCoin;
    }

    private void DestroyCoin(Coin coin)
    {
        coin.Collected -= DestroyCoin;
        Destroy(coin.gameObject);
    }
}