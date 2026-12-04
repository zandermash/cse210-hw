using Raylib_cs;

public class RangedEnemy : Enemy
{
    private float _preferredRange;
    private float _projectileSpeed;

    public RangedEnemy(float x, float y, int maxHp = 35, float speed = 100f, int attackPower = 10, float aggroRange = 550f, float preferredRange = 300f)
        : base(x, y, width: 32, height: 32, maxHp: maxHp, speed: speed, attackPower: attackPower, aggroRange: aggroRange, attackCooldown: 1.8f)
    {
        _preferredRange = preferredRange;
        _projectileSpeed = 360f;
    }

    public override void Update(float deltaTime, GameEngine engine)
    {
        TickAttackTimer(deltaTime);

        Player player = engine.GetPlayer();
        float distance = GetDistanceToPlayer(player);
        if (distance > GetAggroRange()) return;

        Rectangle myBox = GetHitbox();
        Rectangle playerBox = player.GetHitbox();

        float myCenterX = myBox.X + myBox.Width / 2f;
        float myCenterY = myBox.Y + myBox.Height / 2f;
        float targetX = playerBox.X + playerBox.Width / 2f;
        float targetY = playerBox.Y + playerBox.Height / 2f;

        if (distance > _preferredRange)
        {
            MoveToward(targetX, targetY, deltaTime, engine.GetMap());
        }
        else if (distance < _preferredRange * 0.65f)
        {
            MoveToward(targetX, targetY, deltaTime, engine.GetMap(), -0.8f);
        }

        if (IsAttackReady())
        {
            float dirX = targetX - myCenterX;
            float dirY = targetY - myCenterY;
            Projectile shot = new Projectile(myCenterX, myCenterY, dirX, dirY, _projectileSpeed, GetAttackPower());
            engine.AddProjectile(shot);
            ResetAttackTimer();
        }
    }
}