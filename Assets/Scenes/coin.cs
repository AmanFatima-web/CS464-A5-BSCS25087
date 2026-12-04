
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] int value = 1;
    [SerializeField] GameObject collectParticle;

    private bool collected = false;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || collected)
            return;

        collected = true;

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(value);

        if (SfxPlayer.Instance != null)
            SfxPlayer.Instance.PlayPickupSound();

        if (collectParticle != null)
        {
            GameObject effect = Instantiate(
                collectParticle,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 2f);
        }

        PickupPool pool = FindFirstObjectByType<PickupPool>();
        PickupSpin pickup = GetComponent<PickupSpin>();
        Debug.Log("Pool found: " + (pool != null));
        Debug.Log("PickupSpin found: " + (pickup != null));
        if (pool != null && pickup != null)
        {
            pool.Return(pickup);
        }
        else
        {
            Debug.LogError("PickupPool or PickupSpin is missing!");
        }
    }
}
