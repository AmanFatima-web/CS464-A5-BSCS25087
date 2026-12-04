
using System.Text;
using TMPro;
using Unity.Profiling;
using UnityEngine;

public class FrameStats : MonoBehaviour
{
    [Header("HUD Settings")]
    [SerializeField] TMP_Text label;
    [SerializeField] float interval = 0.25f;

    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;

    readonly StringBuilder sb = new StringBuilder(200);

    float accum;
    int frames;
    float timer;

    // Worst frame time during the current run
    float worstFrame;

    void OnEnable()
    {
        batches = ProfilerRecorder.StartNew(
            ProfilerCategory.Render,
            "Batches Count"
        );

        gcAlloc = ProfilerRecorder.StartNew(
            ProfilerCategory.Memory,
            "GC Allocated In Frame"
        );
    }

    void OnDisable()
    {
        if (batches.Valid)
            batches.Dispose();

        if (gcAlloc.Valid)
            gcAlloc.Dispose();
    }

    void Update()
    {
        float currentFrame = Time.unscaledDeltaTime;

        accum += currentFrame;
        frames++;
        timer += currentFrame;

        // Track worst frame during the whole run
        if (currentFrame > worstFrame)
        {
            worstFrame = currentFrame;
        }

        if (timer < interval)
            return;

        float averageMs = (accum / frames) * 1000f;
        float worstMs = worstFrame * 1000f;

        sb.Clear();

        sb.Append("FRAME STATS\n");
        sb.Append("Avg Frame: ")
          .Append(averageMs.ToString("F2"))
          .Append(" ms\n");

        sb.Append("Worst Frame: ")
          .Append(worstMs.ToString("F2"))
          .Append(" ms\n");

        sb.Append("Batches: ")
          .Append(batches.LastValue)
          .Append('\n');

        sb.Append("GC Allocated: ")
          .Append(gcAlloc.LastValue)
          .Append(" B");

        if (label != null)
            label.SetText(sb);

        accum = 0f;
        frames = 0;
        timer = 0f;
    }
}
