using UnityEngine;

public class Enemy : Actor
{
    private const float MIN_DISTANCE = 3f;
    
    private Player _player;
    
    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag(Constants.PLAYER_TAG_NAME).GetComponent<Player>();
    }

    protected override Vector2 GetMoveDirection()
    {
        if (!_player) return Vector2.zero;
        
        var awayDirection = transform.position - _player.transform.position;
        
        if (Vector2.Distance(transform.position, _player.transform.position) > MIN_DISTANCE) return Vector2.zero;
        
        if (awayDirection.sqrMagnitude < 0.0001f) return Vector2.zero;
        
        return awayDirection.normalized;
    }
}
