
using UnityEngine;

public class PickupSpawner : MonoBehaviour
{
    [SerializeField] PickupPool pool;
    [SerializeField] Coin[] existingCoins;

    void Start()
    {
        foreach (Coin coin in existingCoins)
        {
            if (coin == null) continue;

            Vector3 position = coin.transform.position;
            float phase = Random.Range(0f, 6.28f);

            PickupSpin pickup = pool.Rent(position, phase);

            Coin pooledCoin = pickup.GetComponent<Coin>();

            if (pooledCoin != null)
                pooledCoin.enabled = true;

            Destroy(coin.gameObject);
        }
    }
}
