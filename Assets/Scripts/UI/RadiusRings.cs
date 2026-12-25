using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Draws a circle around every fuzzy for each radius the player's graph looks at, so distances can be
/// seen instead of guessed. A circle lights up while another fuzzy's middle is inside it.
/// </summary>
public class RadiusRings : MonoBehaviour
{
    private const int Corners = 72;
    private const float Width = 0.07f;
    private const int SortingOrder = 2;

    private static readonly Color EmptyColor = new Color(0.91f, 0.33f, 0.6f, 0.45f);
    private static readonly Color FilledColor = new Color(0.91f, 0.2f, 0.55f, 1f);

    [SerializeField] private FuzzyManager fuzzyManager;
    [SerializeField] private BehaviorNodeEditor nodeEditor;
    [SerializeField] private Material material;

    private readonly List<LineRenderer> rings = new List<LineRenderer>();
    private readonly List<int> radii = new List<int>();

    private void LateUpdate()
    {
        radii.Clear();
        if (nodeEditor.Graph != null) { nodeEditor.GetRadii(radii); }

        int used = 0;
        foreach (Fuzzy fuzzy in fuzzyManager.Fuzzies)
        {
            Fuzzy closest = fuzzyManager.FindClosest(fuzzy);
            foreach (int radius in radii)
            {
                bool filled = closest != null && (closest.Position - fuzzy.Position).magnitude < radius;
                if (used == rings.Count) { rings.Add(CreateRing()); }
                Show(rings[used++], fuzzy.transform.position, radius, filled ? FilledColor : EmptyColor);
            }
        }
        for (int i = used; i < rings.Count; i++) { rings[i].enabled = false; }
    }

    private static void Show(LineRenderer ring, Vector3 center, float radius, Color color)
    {
        ring.enabled = true;
        ring.transform.position = center;
        ring.transform.localScale = Vector3.one * radius;
        ring.startColor = ring.endColor = color;
    }

    private LineRenderer CreateRing()
    {
        var ring = new GameObject("Radius Ring").AddComponent<LineRenderer>();
        ring.transform.SetParent(transform, false);
        ring.sharedMaterial = material;
        ring.useWorldSpace = false;
        ring.loop = true;
        ring.widthMultiplier = Width;
        ring.sortingOrder = SortingOrder;
        ring.positionCount = Corners;
        for (int i = 0; i < Corners; i++)
        {
            float angle = i * 2f * Mathf.PI / Corners;
            ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f));
        }
        return ring;
    }
}
