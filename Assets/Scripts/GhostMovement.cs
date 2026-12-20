using UnityEngine;
using Pathfinding;


[RequireComponent(typeof(Rigidbody2D))]
public class GhostMovement : MonoBehaviour
{

    [SerializeField] private Transform target;
    [SerializeField] private Transform pacman;
    [SerializeField] private Transform[] targets;

    private int currentTargetIndex = 0;
    private IAstarAI ai;
    private AIDestinationSetter destinationSetter;

    public float speed = 8f;
    public float speedMultiplier = 1f;
    public Vector2 initialDirection;
    public LayerMask obstacleLayer;

    public Rigidbody2D rb { get; private set; }
    public Vector2 direction { get; private set; }
    public Vector2 nextDirection { get; private set; }
    public Vector3 startingPosition { get; private set; }
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startingPosition = transform.position;
    }

    private void Start()
    {
        ai = GetComponent<IAstarAI>();
        ai.destination = targets[currentTargetIndex].position;

        destinationSetter = GetComponent<AIDestinationSetter>();
        destinationSetter.target = targets[currentTargetIndex];

        ResetState();
    }



    public void ResetState()
    {
        speedMultiplier = 1f;
        direction = initialDirection;
        nextDirection = Vector2.zero;
        transform.position = startingPosition;
        rb.isKinematic = false;
        enabled = true;
    }

    private void Update()
    {
        if (ai.reachedDestination)
        {
            if (currentTargetIndex == targets.Length - 1)
            {
                destinationSetter.target = pacman.transform;
            }
            else
            {
                currentTargetIndex++;
                destinationSetter.target = targets[currentTargetIndex];
            }
        }
    }



    private void FixedUpdate()
    {
        
    }

    public void ResetDestination()
    {
        currentTargetIndex = 0;
        destinationSetter.target = targets[currentTargetIndex];
    }


    public void SetDirection(Vector2 direction, bool forced = false)
    {
        // Only set the direction if the tile in that direction is available
        // otherwise we set it as the next direction so it'll automatically be
        // set when it does become available
        if (forced || !Occupied(direction))
        {
            this.direction = direction;
            nextDirection = Vector2.zero;
        }
        else
        {
            nextDirection = direction;
        }
    }

    public bool Occupied(Vector2 direction)
    {
        // If no collider is hit then there is no obstacle in that direction
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, Vector2.one * 0.75f, 0f, direction, 1.5f, obstacleLayer);
        return hit.collider != null;
    }

}
