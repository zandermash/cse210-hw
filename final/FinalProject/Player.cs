using System;
using System.Security.Cryptography.X509Certificates;
using Raylib_cs;

public class Player : Entity
{
    private Inventory _inventory = new Inventory(5);
    private Weapon _equippedWeapon;
    private Armor _equippedArmor;
    private float _facingX = 1;
    private float _facingY = 0;
    private float _attackCooldown = 0f;
    private float _attackTimer = 0f;
    private float _invincibleTimer = 0f;

    public Player(float x, float y)
        : base(x, y, width: 36, height: 36, maxHp: 100, speed: 280f, attackPower: 15)
    {
    }

    public override void Update(float deltaTime, GameEngine engine)
    {
        float dirX = 0;
        float dirY = 0;

        if (_attackCooldown > 0f) _attackCooldown -= deltaTime;
        if (_attackTimer > 0f) _attackTimer -= deltaTime;
        if (_invincibleTimer > 0f) _invincibleTimer -= deltaTime;

        if (Raylib.IsKeyDown(KeyboardKey.W)) dirY -= 1;
        if (Raylib.IsKeyDown(KeyboardKey.S)) dirY += 1;
        if (Raylib.IsKeyDown(KeyboardKey.A)) dirX -= 1;
        if (Raylib.IsKeyDown(KeyboardKey.D)) dirX += 1;

        if (dirX != 0 && dirY != 0)
        {
            float length = MathF.Sqrt(dirX * dirX + dirY * dirY);
            dirX /= length;
            dirY /= length;
        }

        if (dirX != 0 || dirY != 0)
        {
            _facingX = dirX;
            _facingY = dirY;

            float moveX = dirX * GetSpeed() * deltaTime;
            float moveY = dirY * GetSpeed() * deltaTime;
            MoveAndCollide(moveX, moveY, engine.GetMap());
        }

        if ((Raylib.IsKeyPressed(KeyboardKey.Space) || Raylib.IsMouseButtonPressed(MouseButton.Left)) && _attackCooldown <= 0f)
        {
            _attackTimer = 0.15f;
            _attackCooldown = 0.35f;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.One)) _inventory.UseItem(0, this);
        if (Raylib.IsKeyPressed(KeyboardKey.Two)) _inventory.UseItem(1, this);
        if (Raylib.IsKeyPressed(KeyboardKey.Three)) _inventory.UseItem(2, this);
        if (Raylib.IsKeyPressed(KeyboardKey.Four)) _inventory.UseItem(3, this);
        if (Raylib.IsKeyPressed(KeyboardKey.Five)) _inventory.UseItem(4, this);
    }

    public override void TakeDamage(int amount)
    {
        if (_invincibleTimer > 0f) return;

        int finalDamage = amount;

        if (_equippedArmor != null)
        {
            finalDamage -= _equippedArmor.GetDamageReduction();
            finalDamage = Math.Max(1, finalDamage);
        }

        base.TakeDamage(finalDamage);
        _invincibleTimer = 0.75f;
    }

    public int GetTotalAttackPower()
    {
        int total = GetAttackPower();

        if (_equippedWeapon != null)
        {
            total += _equippedWeapon.GetBonusDamage();
        }

        return total;
    }

    public bool IsAttacking()
    {
        return _attackTimer > 0f;
    }

    public bool IsInvincible()
    {
        return _invincibleTimer > 0f;
    }

    public Rectangle GetAttackHitbox()
    {
        Rectangle myBox = GetHitbox();
        float swingSize = 46f;
        float reach = 38f;

        float centerX = myBox.X + myBox.Width / 2f + (_facingX * reach);
        float centerY = myBox.Y + myBox.Height / 2f + (_facingY * reach);

        return new Rectangle(centerX - swingSize / 2f, centerY - swingSize / 2f, swingSize, swingSize);
    }

    public void EquipWeapon(Weapon weapon)
    {
        _equippedWeapon = weapon;
    }

    public void EquipArmor(Armor armor)
    {
        _equippedArmor = armor;
    }

    public Inventory GetInventory()
    {
        return _inventory;
    }

    public Weapon GetEquippedWeapon()
    {
        return _equippedWeapon;
    }

    public Armor GetEquippedArmor()
    {
        return _equippedArmor;
    }
}