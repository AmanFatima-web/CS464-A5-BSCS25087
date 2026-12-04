using System.Collections.Generic;
using UnityEngine;

// Ek baar banao, baad mein sirf hilao: Instantiate/Destroy per frame nahi.
public class PickupPool : MonoBehaviour
{
    [SerializeField] PickupSpin prefab;
    [SerializeField] int prewarm = 12;

    readonly Stack<PickupSpin> free = new Stack<PickupSpin>();

    void Start()
    {
        for (int i = 0; i < prewarm; i++)
        {
            PickupSpin item = Make();
            item.gameObject.SetActive(false);
            free.Push(item);
        }
    }

    PickupSpin Make() => Instantiate(prefab, transform);

    public PickupSpin Rent(Vector3 position, float phase = 0f)
    {
        PickupSpin item = free.Count > 0 ? free.Pop() : Make();
        item.transform.position = position;
        item.bobPhase = phase;
        item.gameObject.SetActive(true);
        return item;
    }

    public void Return(PickupSpin item)
    {
        item.gameObject.SetActive(false);
        free.Push(item);
    }
}
