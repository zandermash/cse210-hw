using Raylib_cs;
using System;

public class BossEnemy : Enemy
{
    private float _shootTimer = 2.0f;

    public BossEnemy(float x, float y, int maxHp = 220, float speed = 115f, int attackPower = 20, float aggroRange = 1620f)
        : base(x, y, width: 64, height: 64, maxHp: maxHp, speed: speed, attackPower: attackPower, aggroRange: aggroRange, attackCooldown: 1.0f)
    {
    }

    public override void Update(float deltaTime, GameEngine engine)
{
    Player player = engine.GetPlayer();
    Rectangle myBox = GetHitbox();
    Rectangle playerBox = player.GetHitbox();

    float myCenterX = myBox.X + myBox.Width / 2f;
    float myCenterY = myBox.Y + myBox.Height / 2f;
    float playerCenterX = playerBox.X + playerBox.Width / 2f;
    float playerCenterY = playerBox.Y + playerBox.Height / 2f;

    float dx = playerCenterX - myCenterX;
    float dy = playerCenterY - myCenterY;
    float distance = MathF.Sqrt(dx * dx + dy * dy);

    if (distance > 0f)
    {
        float moveX = (dx / distance) * GetSpeed() * deltaTime;
        float moveY = (dy / distance) * GetSpeed() * deltaTime;
        MoveAndCollide(moveX, moveY, engine.GetMap());
    }

    _shootTimer -= deltaTime;
    if (_shootTimer <= 0f)
    {
        float baseAngle = MathF.Atan2(dy, dx);
        float[] spreadOffsets = { -0.3f, 0f, 0.3f };

        foreach (float offset in spreadOffsets)
        {
            float dirX = MathF.Cos(baseAngle + offset);
            float dirY = MathF.Sin(baseAngle + offset);

            engine.AddProjectile(new Projectile(myCenterX, myCenterY, dirX, dirY, 320f, 15));
        }

        _shootTimer = (GetHp() <= GetMaxHp() / 2) ? 1.1f : 2.0f;
    }
}
}