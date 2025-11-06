using UnityEngine;

/// <summary>
/// Base class for actors on scene.
/// </summary>
[RequireComponent(typeof(CircleCollider2D)), RequireComponent(typeof(Rigidbody2D))]
public abstract class Actor : MonoBehaviour
{
    [Min(0f)]
    [SerializeField] 
    private float moveSpeed;
    
    private CircleCollider2D _circleCollider;
    private Rigidbody2D _rigidbody2D;

    public bool CanMove { get; set; } = true;

    protected abstract Vector2 GetMoveDirection();

    protected virtual void Awake()
    {
        _circleCollider = GetComponent<CircleCollider2D>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!CanMove) return;
        
        var direction = GetMoveDirection();
        
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        var next = _rigidbody2D.position + direction * moveSpeed * Time.fixedDeltaTime;
        var clamped = (Vector2)ScreenBounds.ClampInside(next, _circleCollider.radius);
        _rigidbody2D.MovePosition(clamped);
    }
    
    public float GetRadius => _circleCollider.radius;
}
