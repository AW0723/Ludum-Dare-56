using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static BehaviorTypes;

/// <summary>A goal. Hexagons (Stay) must be occupied right now, triangles (Once) only need one visit.</summary>
public class Target : MonoBehaviour
{
    public enum TargetType
    {
        Stay,
        Once,
    }

    private static readonly Color FilledOutline = new Color(0.12f, 0.68f, 0.36f);
    private static readonly Color[] ColorTints =
    {
        new Color(0.62f, 0.62f, 0.66f),
        new Color(0.66f, 0.93f, 0.62f),
        new Color(1f, 0.62f, 0.60f),
    };
    private static readonly List<Collider2D> overlapBuffer = new List<Collider2D>();

    public TargetType targetType;
    public TMP_Text targetText;
    [SerializeField] private SpriteRenderer outline;
    [SerializeField] private SpriteRenderer fill;

    private Collider2D area;
    private TargetSpawn spawn;
    private bool wasVisited;
    private Vector3 baseScale;
    private float pulse;

    public bool IsFilled { get; private set; }

    private void Awake()
    {
        area = GetComponent<Collider2D>();
    }

    private void Update()
    {
        pulse = Mathf.MoveTowards(pulse, 0f, Time.deltaTime * 3f);
        transform.localScale = baseScale;
        fill.transform.localScale = Vector3.one * (0.88f - 0.18f * pulse);
    }

    public void Setup(TargetSpawn targetSpawn)
    {
        spawn = targetSpawn;
        transform.position = spawn.position;
        transform.localScale = baseScale = Vector3.one * spawn.scale;
        fill.color = spawn.needsColor ? ColorTints[(int)spawn.color] : Color.white;
        ResetState();
    }

    public void ResetState()
    {
        wasVisited = false;
        IsFilled = false;
        Refresh(0);
    }

    /// <summary>Counts the fuzzies touching this target. Called after every physics step.</summary>
    public void Evaluate()
    {
        overlapBuffer.Clear();
        area.OverlapCollider(new ContactFilter2D().NoFilter(), overlapBuffer);

        int count = 0;
        foreach (Collider2D other in overlapBuffer)
        {
            if (other.TryGetComponent(out Fuzzy fuzzy) && (!spawn.needsColor || fuzzy.signal == spawn.color))
            {
                count++;
            }
        }

        bool enough = count >= spawn.count;
        wasVisited |= enough;
        bool filled = targetType == TargetType.Once ? wasVisited : enough;
        if (filled && !IsFilled) { pulse = 1f; }
        IsFilled = filled;
        Refresh(count);
    }

    private void Refresh(int count)
    {
        int remaining = IsFilled ? 0 : Mathf.Max(0, spawn.count - count);
        targetText.text = remaining.ToString();
        outline.color = IsFilled ? FilledOutline : Color.black;
    }
}
