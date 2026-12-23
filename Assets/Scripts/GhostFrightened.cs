using Pathfinding;
using UnityEngine;

public class GhostFrightened : GhostBehavior
{
    public SpriteRenderer body;
    public SpriteRenderer eyes;
    public SpriteRenderer blue;
    public SpriteRenderer white;

    [SerializeField] private Transform pacman;
    [SerializeField] private Transform[] fleePoints;

    private bool eaten;
    private bool hasSavedSpeed;
    private IAstarAI ai;
    private AIDestinationSetter destinationSetter;
    private AIPath aiPath;
    private float normalMaxSpeed;
    private float nextPickTime;

    public override void Enable(float duration)
    {
        base.Enable(duration);

        body.enabled = false;
        eyes.enabled = false;
        blue.enabled = true;
        white.enabled = false;

        CancelInvoke(nameof(Flash));
        Invoke(nameof(Flash), duration / 2f);

        PickFarthestPoint();
    }

    public override void Disable()
    {
        base.Disable();

        CancelInvoke(nameof(Flash));

        body.enabled = true;
        eyes.enabled = true;
        blue.enabled = false;
        white.enabled = false;
    }

    private void Eaten()
    {
        eaten = true;
        CancelInvoke(nameof(Flash));

        ghost.SetPosition(ghost.home.inside.position);
        ghost.home.Enable(duration);

        body.enabled = false;
        eyes.enabled = true;
        blue.enabled = false;
        white.enabled = false;
    }

    private void Flash()
    {
        if (!eaten)
        {
            blue.enabled = false;
            white.enabled = true;
            white.GetComponent<AnimatedSprite>().Restart();
        }
    }

    private void OnEnable()
    {
        if (ai == null) ai = GetComponent<IAstarAI>();
        if (destinationSetter == null) destinationSetter = GetComponent<AIDestinationSetter>();
        if (aiPath == null) aiPath = GetComponent<AIPath>();

        blue.GetComponent<AnimatedSprite>().Restart();
        ghost.movement.speedMultiplier = 0.5f;
        eaten = false;
        nextPickTime = 0f;

        if (destinationSetter != null) destinationSetter.enabled = false;
        if (aiPath != null)
        {
            if (!hasSavedSpeed && aiPath.maxSpeed > 0.1f)
            {
                normalMaxSpeed = aiPath.maxSpeed;
                hasSavedSpeed = true;
            }
            aiPath.maxSpeed = normalMaxSpeed * 0.75f; // Sube a 0.8f si sigue lento
        }

        PickFarthestPoint();
    }

    private void OnDisable()
    {
        ghost.movement.speedMultiplier = 1f;
        eaten = false;

        if (aiPath != null && normalMaxSpeed > 0f) aiPath.maxSpeed = normalMaxSpeed;
        if (destinationSetter != null) destinationSetter.enabled = true;
    }

    private void Update()
    {
        if (!enabled || eaten || ai == null) return;
        if (aiPath != null && aiPath.pathPending) return;

        if (ai.reachedDestination || Time.time >= nextPickTime)
        {
            nextPickTime = Time.time + 2f;
            PickFarthestPoint();
        }
    }

    private void PickFarthestPoint()
    {
        if (ai == null || pacman == null || fleePoints == null || fleePoints.Length == 0) return;

        Transform bestPoint = null;
        float maxDist = -1f;

        for (int i = 0; i < fleePoints.Length; i++)
        {
            if (fleePoints[i] == null) continue;
            float dist = (fleePoints[i].position - pacman.position).sqrMagnitude;
            if (dist > maxDist)
            {
                maxDist = dist;
                bestPoint = fleePoints[i];
            }
        }

        if (bestPoint != null && ai.destination != bestPoint.position)
        {
            ai.destination = bestPoint.position;
            ai.SearchPath();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            if (enabled)
            {
                Eaten();
            }
        }
    }
}
