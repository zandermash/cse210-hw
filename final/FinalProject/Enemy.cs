using System;
using Raylib_cs;

public abstract class Enemy : Entity
{
    private float _aggroRange;
    private float _attackCooldown;
    private float _attackTimer = 0f;

    public Enemy(float x, float y, int width, int height, int maxHp, float speed, int attackPower, float aggroRange, float attackCooldown)
        : base(x, y, width, height, maxHp, speed, attackPower)
    {
        _aggroRange = aggroRange;
        _attackCooldown = attackCooldown;
    }
    protected float GetAggroRange()
    {
        return _aggroRange;
    }
    protected bool IsAttackReady()
    {
        return _attackTimer <= 0f;
    }
    protected void ResetAttackTimer()
    {
        _attackTimer = _attackCooldown;
    }

    protected void TickAttackTimer(float deltaTime)
    {
        if (_attackTimer > 0f)
        {
            _attackTimer -= deltaTime;
        }
    }

    protected float GetDistanceToPlayer(Player player)
    {
        Rectangle myBox = GetHitbox();
        Rectangle playerBox = player.GetHitbox();

        float dx = (playerBox.X + playerBox.Width / 2f) - (myBox.X + myBox.Width / 2f);
        float dy = (playerBox.Y + playerBox.Height / 2f) - (myBox.Y + myBox.Height / 2f);
        return MathF.Sqrt(dx * dx + dy * dy);
    }

    protected void MoveToward(float targetX, float targetY, float deltaTime, DungeonMap map, float speedMultiplier = 1f)
    {
        Rectangle myBox = GetHitbox();
        float centerX = myBox.X + myBox.Width / 2f;    
        float centerY = myBox.Y + myBox.Height /2f;

        float dx = targetX - centerX;
        float dy = targetY - centerY;
        float length = MathF.Sqrt(dx * dx + dy * dy);

        if (length > 1f)
        {
            float moveX = (dx / length) * GetSpeed() * speedMultiplier * deltaTime;
            float moveY = (dy / length) * GetSpeed() * speedMultiplier * deltaTime;
            MoveAndCollide(moveX, moveY, map);
        }
    }
}