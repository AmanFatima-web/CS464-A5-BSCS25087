
using System.Collections;
using UnityEngine;

public class LevelIntro : MonoBehaviour
{
    [SerializeField] private Door door;
    [SerializeField] private float doorAtSeconds = 0.9f;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(doorAtSeconds);

        if (door != null)
        {
            door.SetOpen(true);
        }
    }
}
