using System;
using Raylib_cs;

public abstract class Entity
{
    private float _x;
    private float _y;
    private int _width;
    private int _height;
    private int _hp;
    private int _maxHp;
    private float _speed;
    private int _attackPower;

    public Entity(float x, float y, int width, int height, int maxHp, float speed, int attackPower)
    {
        _x = x;
        _y = y;
        _width = width;
        _height = height;
        _maxHp = maxHp;
        _hp = maxHp;
        _speed = speed;
        _attackPower = attackPower;
    }

    public float GetX()
    {
        return _x;
    }
    public float GetY()
    {
        return _y;
    }
    public int GetHp()
    {
        return _hp;
    }
    public int GetMaxHp()
    {
        return _maxHp;
    }
    public float GetSpeed()
    {
        return _speed;
    }
    public int GetAttackPower()
    {
        return _attackPower;
    }
    public bool IsAlive()
    {
        return _hp > 0;
    }

    public Rectangle GetHitbox()
    {
        return new Rectangle(_x, _y, _width, _height);
    }

    public void Heal(int amount)
    {
        _hp = Math.Min(_maxHp, _hp + amount);
    }

    public virtual void TakeDamage(int amount)
    {
        _hp = Math.Max(0, _hp - amount);
    }

    protected void MoveAndCollide(float dx, float dy, DungeonMap map)
    {
        _x += dx;
        if (map.IsCollidingWithWall(GetHitbox()))
        {
            _x -= dx;
        }

        _y += dy;
        if (map.IsCollidingWithWall(GetHitbox()))
        {
            _y -= dy;
        }
    }
    public void SetPosition(float x, float y)
    {
        _x = x;
        _y = y;
    }

    public abstract void Update(float deltaTime, GameEngine engine);
}