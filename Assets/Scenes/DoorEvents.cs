using UnityEngine;

// Door ke Hinge/root object par lagao (wahi jahan Animator hai).
// Animation Event: Function = PlaySound, String = door-open (0.02 s) / door-shut (0.58 s).
[RequireComponent(typeof(AudioSource))]
public class DoorEvents : MonoBehaviour
{
    [SerializeField] AudioClip doorOpen;
    [SerializeField] AudioClip doorShut;

    AudioSource source;

    void Awake() => source = GetComponent<AudioSource>();

    public void PlaySound(string which)
    {
        switch (which)
        {
            case "door-open":
                if (doorOpen != null) source.PlayOneShot(doorOpen);
                break;

            case "door-shut":
                if (doorShut != null) source.PlayOneShot(doorShut);
                break;
        }
    }
}
