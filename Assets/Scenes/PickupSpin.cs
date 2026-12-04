
using UnityEngine;

public class PickupSpin : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private float degreesPerSecond = 90f;
    [SerializeField] private float bobHeight = 0.12f;
    [SerializeField] private float bobSpeed = 1.5f;

    public float bobPhase;

    private Vector3 basePos;

    void Awake()
    {
        if (visual == null)
        {
            Debug.LogError("Visual is not assigned on " + gameObject.name);
            enabled = false;
            return;
        }

        basePos = visual.localPosition;
    }

    void Update()
    {
        if (visual == null)
        {
            enabled = false;
            return;
        }

        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);

        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;

        visual.localPosition = basePos + new Vector3(0f, bob, 0f);
    }
}
