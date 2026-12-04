using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Ek script, har level mein. Row scene ke build index se aati hai (row 0 = menu).
public class LevelLighting : MonoBehaviour
{
    [System.Serializable]
    public struct Look
    {
        public string mood;
        public Color sun;
        public float intensity;
        public Color ambient;
        public Color fog;
        public float fogDensity;
    }

    [SerializeField] Light sun;
    [SerializeField] Look[] looks;          // Inspector mein 6 rows: menu + 5 levels
    [SerializeField] float riseSeconds = 1.5f;

    Look current;

    void Awake()
    {
        int i = Mathf.Clamp(SceneManager.GetActiveScene().buildIndex, 0, looks.Length - 1);
        current = looks[i];

        RenderSettings.ambientMode = AmbientMode.Flat;   // pehli line zaroori: Skybox mode ambient ignore karta hai
        RenderSettings.ambientLight = current.ambient;
        RenderSettings.fog = current.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = current.fog;
        RenderSettings.fogDensity = current.fogDensity;

        sun.color = current.sun;
        sun.intensity = 0f;                              // intro mein 0 se upar jayega
    }

    void Start() => StartCoroutine(Rise());

    IEnumerator Rise()
    {
        float t = 0f;
        while (t < riseSeconds)
        {
            t += Time.deltaTime;
            sun.intensity = Mathf.SmoothStep(0f, current.intensity, t / riseSeconds);
            yield return null;
        }
        sun.intensity = current.intensity;
    }
}
