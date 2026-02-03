using UnityEngine;

/// <summary>
/// Attach to a GameObject to make it wander within a rectangular area on the X-Y plane.
/// The rectangle is centered on the object's starting position.
/// The object faces the direction it is traveling and starts facing positive Y.
/// </summary>
public class PlaneWanderMovement : MonoBehaviour
{
    [Header("Bounds (rectangle centered at start position)")]
    [Tooltip("Total width of the rectangle along the X axis (extends half this amount each side)")]
    [SerializeField] private float boundsWidthX = 10f;

    [Tooltip("Total height of the rectangle along the Y axis (extends half this amount each side)")]
    [SerializeField] private float boundsHeightY = 10f;

    [Header("Movement")]
    [Tooltip("Movement speed in units per second")]
    [SerializeField] private float moveSpeed = 3f;

    [Tooltip("Distance within which the object is considered to have reached the destination")]
    [SerializeField] private float arrivalThreshold = 0.1f;

    [Header("Optional: confine Z")]
    [Tooltip("If true, Z position is locked to start Z")]
    [SerializeField] private bool lockZPosition = true;

    private Vector3 _startPosition;
    private Vector3 _destination;
    private bool _hasDestination;

    private void Start()
    {
        _startPosition = transform.position;
        SelectNewDestination();
    }

    private void Update()
    {
        if (!_hasDestination)
            return;

        Vector3 current = transform.position;
        Vector3 target = _destination;
        if (lockZPosition)
            target.z = _startPosition.z;

        Vector3 direction = (target - current);
        direction.z = 0f;

        if (direction.sqrMagnitude > 0.001f)
            FaceDirection(direction);

        Vector3 newPosition = Vector3.MoveTowards(current, target, moveSpeed * Time.deltaTime);
        if (lockZPosition)
            newPosition.z = _startPosition.z;

        transform.position = newPosition;

        float distanceToDestination = Vector2.Distance(
            new Vector2(transform.position.x, transform.position.y),
            new Vector2(_destination.x, _destination.y)
        );

        if (distanceToDestination <= arrivalThreshold)
            SelectNewDestination();
    }

    private void SelectNewDestination()
    {
        float halfX = boundsWidthX * 0.5f;
        float halfY = boundsHeightY * 0.5f;
        float x = _startPosition.x + Random.Range(-halfX, halfX);
        float y = _startPosition.y + Random.Range(-halfY, halfY);
        _destination = new Vector3(x, y, _startPosition.z);
        _hasDestination = true;
    }

    /// <summary>
    /// Rotate so the object's front (local +Z) faces the given direction on the XY plane.
    /// Uses LookRotation so the forward axis points along movement; world up is +Z.
    /// </summary>
    private void FaceDirection(Vector3 direction)
    {
        direction.z = 0f;
        if (direction.sqrMagnitude < 0.0001f)
            return;

        Vector3 forward = direction.normalized;
        Quaternion look = Quaternion.LookRotation(forward, Vector3.forward);
        Quaternion flip = Quaternion.AngleAxis(180f, forward);
        transform.rotation = flip * look;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? _startPosition : transform.position;
        Vector3 size = new Vector3(boundsWidthX, boundsHeightY, 0f);
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawWireCube(center, size);
    }
#endif
}
