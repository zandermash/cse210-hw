using System.Collections.Generic;
using System.Data;
using Raylib_cs;

public class GameEngine
{
    private Player _player;
    private List<Entity> _entities = new List<Entity>();
    private List<Projectile> _projectiles = new List<Projectile>();
    private HashSet<Entity> _hitThisSwing = new HashSet<Entity>();
    private DungeonMap _map;
    private bool _isGameOver = false;
    private List<Item> _groundItems = new List<Item>();

    public GameEngine(int screenWidth, int screenHeight)
    {
        _map = new DungeonMap(screenWidth, screenHeight);
        _player = new Player(100, (screenHeight / 2f) - 18);
        
        _entities.Add(_player);
        _entities.Add(new MeleeEnemy(screenWidth * 0.55f, screenHeight * 0.22f));
        _entities.Add(new MeleeEnemy(screenWidth * 0.65f, screenHeight * 0.70f));
        _entities.Add(new RangedEnemy(screenWidth * 0.80f, screenHeight * 0.45f));

        _groundItems.Add(new Weapon("Iron Sword", 220, 200, 10));
        _groundItems.Add(new Armor("Leather Armor", 500, 620, 5));
        _groundItems.Add(new Potion("Health Potion", 950, 200, 30));
    }

    public void Update(float deltaTime)
    {
        if (_isGameOver) return;

        foreach (Entity entity in _entities)
        {
            entity.Update(deltaTime, this);
        }

        foreach (Projectile projectile in _projectiles)
        {
            projectile.Update(deltaTime, _map);
        }

        HandleCombat();
        HandleItemPickups();
        CleanupDeadEntities();
        
    }

    public void HandleCombat()
    {
        if (_player.IsAttacking())
        {
            Rectangle attackBox = _player.GetAttackHitbox();
            foreach (Entity entity in _entities)
            {
                if (entity is Enemy && !_hitThisSwing.Contains(entity) && Raylib.CheckCollisionRecs(attackBox, entity.GetHitbox()))
                {
                    entity.TakeDamage(_player.GetTotalAttackPower());
                    _hitThisSwing.Add(entity);
                }
            }
        }
        else
        {
            _hitThisSwing.Clear();
        }

        Rectangle playerBox = _player.GetHitbox();
        foreach (Entity entity in _entities)
        {
            if (entity is Enemy && Raylib.CheckCollisionRecs(entity.GetHitbox(), playerBox))
            {
                _player.TakeDamage(entity.GetAttackPower());
            }
        }

        foreach (Projectile projectile in _projectiles)
        {
            if (projectile.IsActive() && Raylib.CheckCollisionRecs(projectile.GetHitbox(), playerBox))
            {
                _player.TakeDamage(projectile.GetDamage());
                projectile.Deactivate();
            }
        }
    }

    public void CleanupDeadEntities()
    {
        _entities.RemoveAll(entity => entity is Enemy && !entity.IsAlive());
        _projectiles.RemoveAll(projectile => !projectile.IsActive());
        _groundItems.RemoveAll(item => item.IsPickedUp());

        if (!_player.IsAlive())
        {
            _isGameOver = true;
        }
    }

    public void HandleItemPickups()
    {
        Rectangle playerBox = _player.GetHitbox();

        foreach (Item item in _groundItems)
        {
            if (!item.IsPickedUp() && Raylib.CheckCollisionRecs(playerBox, item.GetHitbox()))
            {
                if (_player.GetInventory().AddItem(item))
                {
                    item.PickUp();
                }
            }
        }
    }

    public void AddProjectile(Projectile projectile)
    {
        _projectiles.Add(projectile);
    }
    public List<Projectile> GetProjectiles()
    {
        return _projectiles;
    }
    public Player GetPlayer()
    {
        return _player;
    }

    public List<Item> GetGroundItems()
    {
        return _groundItems;
    }
    public List<Entity> GetEntities()
    {
        return _entities;
    }
    public DungeonMap GetMap()
    {
        return _map;
    }
    public bool IsGameOver()
    {
        return _isGameOver;
    }
}