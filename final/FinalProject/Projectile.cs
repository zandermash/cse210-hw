using System;
using System.Security.Cryptography.X509Certificates;
using Raylib_cs;

public class Projectile
{
    private float _x;
    private float _y;
    private float _dirX;
    private float _dirY;
    private float _speed;
    private int _damage;
    private float _radius = 7f;
    private bool _isActive = true;

    public Projectile(float x, float y, float dirX, float dirY, float speed, int damage)
    {
        _x = x;
        _y = y;

        float length = MathF.Sqrt(dirX * dirX + dirY * dirY);
        if (length > 0)
        {
            _dirX = dirX / length;
            _dirY = dirY / length;
        }

        _speed = speed;
        _damage = damage;
    }

    public void Update(float deltaTime, DungeonMap map)
    {
        if (!_isActive) return;

        _x += _dirX * _speed * deltaTime;
        _y += _dirY * _speed * deltaTime;

        if (map.IsCollidingWithWall(GetHitbox()))
        {
            Deactivate();
        }
    }

public Rectangle GetHitbox()
    {
        return new Rectangle(_x - _radius, _y - _radius, _radius * 2, _radius * 2);
    }

public float GetX()
    {
        return _x;
    }
public float GetY()
    {
        return _y;
    }
public float Getradius()
    {
        return _radius;
    }
public int GetDamage()
    {
        return _damage;
    }
public bool IsActive()
    {
        return _isActive;
    }
public void Deactivate()
    {
        _isActive = false;
    }
}