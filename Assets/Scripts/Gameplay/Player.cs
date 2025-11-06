using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Actor
{
    private InputAction _playerInputAction;
    private Vector2 _inputVector;
    
    protected override Vector2 GetMoveDirection()
    {
        var context = InputManager.Instance.MoveContext;

        _inputVector = context.ReadValue<Vector2>();
        
        if (_inputVector.sqrMagnitude > 1f)
        {
            _inputVector.Normalize();
        }
        
        return _inputVector;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(Constants.ENEMY_TAG_NAME)) return;
        
        var enemy = other.gameObject.GetComponent<Enemy>();
        enemy.CanMove = false;
    }
}
