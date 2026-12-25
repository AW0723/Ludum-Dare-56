using UnityEngine;

/// <summary>Gentle breathing motion for decorative fuzzies.</summary>
public class IdleWobble : MonoBehaviour
{
    private Vector3 baseScale;
    private float phase;

    private void Awake()
    {
        baseScale = transform.localScale;
        phase = Random.value * 10f;
    }

    private void Update()
    {
        float squash = Mathf.Sin((Time.time + phase) * 2.5f) * 0.035f;
        transform.localScale = Vector3.Scale(baseScale, new Vector3(1f + squash, 1f - squash, 1f));
        transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin((Time.time + phase) * 1.3f) * 4f);
    }
}
