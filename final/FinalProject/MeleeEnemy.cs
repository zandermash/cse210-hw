using Raylib_cs;

public class MeleeEnemy : Enemy
{
    public MeleeEnemy(float x, float y, int maxHp = 45, float speed = 135f, int attackPower = 12, float aggroRange = 420f)
        : base(x, y, width: 34, height: 34, maxHp: maxHp, speed: speed, attackPower: attackPower, aggroRange: aggroRange, attackCooldown: 1.0f)
    {   
    }

    public override void Update(float deltaTime, GameEngine engine)
    {
        Player player = engine.GetPlayer();
        if (GetDistanceToPlayer(player) <= GetAggroRange())
        {
            Rectangle playerBox = player.GetHitbox();
            float targetX = playerBox.X + playerBox.Width / 2f;
            float targetY = playerBox.Y + playerBox.Height / 2f;
            MoveToward(targetX, targetY, deltaTime, engine.GetMap());
        }
    }


}