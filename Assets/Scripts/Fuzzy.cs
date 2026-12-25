using System.Collections.Generic;
using UnityEngine;
using static BehaviorTypes;

/// <summary>
/// One creature. It senses its closest neighbour and carries out the decision it is given;
/// FuzzyManager owns the simulation loop.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Fuzzy : MonoBehaviour
{
    public const float MovementSpeed = 1f;

    public FuzzyData fuzzyData;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody2D body;
    private Signal _signal;
    private float phase;
    private float celebrateUntil;

    public MovementType CurrentMovement { get; private set; }

    public Signal signal
    {
        get => _signal;
        set
        {
            _signal = value;
            spriteRenderer.sprite = fuzzyData.coloredSprites[(int)value];
        }
    }

    public Vector2 Position => body.position;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.freezeRotation = true;
        phase = Random.value * 10f;
    }

    private void Update()
    {
        AnimateSprite();
    }

    public void Place(Vector2 position, Signal color)
    {
        transform.position = position;
        body.position = position;
        signal = color;
        CurrentMovement = MovementType.Idle;
        body.velocity = Vector2.zero;
    }

    public void Apply(FuzzyDecision decision)
    {
        CurrentMovement = decision.movement;
        if (decision.color != _signal) { signal = decision.color; }
    }

    /// <summary>Sets the velocity for the coming physics step.</summary>
    public void UpdateVelocity(IReadOnlyList<Fuzzy> others, float deltaTime)
    {
        Fuzzy closest = FindClosest(others);
        body.velocity = closest == null
            ? Vector2.zero
            : GetDirection(closest.Position - Position, deltaTime) * MovementSpeed;
    }

    public void Stop()
    {
        CurrentMovement = MovementType.Idle;
        body.velocity = Vector2.zero;
    }

    public void Celebrate(float seconds)
    {
        celebrateUntil = Time.time + seconds;
    }

    public Fuzzy FindClosest(IReadOnlyList<Fuzzy> others)
    {
        float closestDist = float.MaxValue;
        Fuzzy closest = null;
        for (int i = 0; i < others.Count; i++)
        {
            Fuzzy other = others[i];
            if (other == this) { continue; }
            float dist = (other.Position - Position).sqrMagnitude;
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = other;
            }
        }
        return closest;
    }

    private Vector2 GetDirection(Vector2 toClosest, float deltaTime)
    {
        switch (CurrentMovement)
        {
            case MovementType.TowardsClosest: return toClosest.normalized;
            case MovementType.AwayClosest: return -toClosest.normalized;
            case MovementType.ClockwiseClosest: return OrbitDirection(toClosest, 1f, deltaTime);
            case MovementType.CounterClockwiseClosest: return OrbitDirection(toClosest, -1f, deltaTime);
            default: return Vector2.zero;
        }
    }

    // Walking along the tangent slowly spirals outwards, so lean in by half a step to hold the distance.
    private static Vector2 OrbitDirection(Vector2 toClosest, float turn, float deltaTime)
    {
        float distance = toClosest.magnitude;
        if (distance < 0.0001f) { return Vector2.zero; }

        Vector2 inward = toClosest / distance;
        Vector2 tangent = new Vector2(-inward.y, inward.x) * turn;
        float lean = Mathf.Clamp01(MovementSpeed * deltaTime / (2f * distance));
        return (tangent + inward * lean).normalized;
    }

    // Purely cosmetic: only the child sprite moves, never the collider.
    private void AnimateSprite()
    {
        float t = Time.time + phase;
        bool moving = body.velocity.sqrMagnitude > 0.01f;
        float squash = Mathf.Sin(t * (moving ? 12f : 3f)) * (moving ? 0.06f : 0.025f);
        float hop = Time.time < celebrateUntil ? Mathf.Abs(Mathf.Sin(t * 9f)) * 0.35f : 0f;

        Transform visual = spriteRenderer.transform;
        visual.localScale = new Vector3(1f + squash, 1f - squash, 1f);
        visual.localPosition = new Vector3(0f, hop, 0f);
        float tilt = moving ? -body.velocity.x * 8f : 0f;
        visual.localRotation = Quaternion.Lerp(visual.localRotation, Quaternion.Euler(0f, 0f, tilt), Time.deltaTime * 8f);
    }
}
