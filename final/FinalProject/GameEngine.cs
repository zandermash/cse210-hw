using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata;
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
    private int _screenWidth;
    private int _screenHeight;
    private int _currentLevel = 1;
    private int _maxLevels = 3;
    private bool _isVictory = false;


    public GameEngine(int screenWidth, int screenHeight)
    {
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        _map = new DungeonMap(screenWidth, screenHeight);
        _player = new Player(100, (screenHeight / 2f) - 18);
        
        _entities.Add(_player);
        LoadLevel(_currentLevel);
    }

    public void Update(float deltaTime)
    {
        if (_isGameOver || _isVictory) return;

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
        HandleLevelExit();
        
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

    private void HandleLevelExit()
    {
        if (IsRoomCleared() && Raylib.CheckCollisionRecs(_player.GetHitbox(), _map.GetExitDoor()))
        {
            _currentLevel++;
            if (_currentLevel > _maxLevels)
            {
                _isVictory = true;
            }
            else
            {
                LoadLevel(_currentLevel);
            }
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

    public bool IsRoomCleared()
    {
        return !_entities.Exists(entity => entity is Enemy);
    }

    private void LoadLevel(int level)
    {
        _projectiles.Clear();
        _groundItems.Clear();
        _hitThisSwing.Clear();
        _entities.RemoveAll(entity => entity is Enemy);

        _player.SetPosition(100, (_screenHeight / 2f) - 18);

        switch (level)
        {
            case 1:
                _entities.Add(new MeleeEnemy(_screenWidth * 0.55f, _screenHeight * 0.22f));
                _entities.Add(new MeleeEnemy(_screenWidth * 0.65f, _screenHeight * 0.70f));
                _entities.Add(new RangedEnemy(_screenWidth * 0.80f, _screenHeight * 0.45f));

                _groundItems.Add(new Weapon("Iron Sword", 220, 200, 10));
                _groundItems.Add(new Armor("Leather Armor", 500, 620, 5));
                _groundItems.Add(new Potion("Health Potion", 950, 200, 30));
                break;

            case 2:
                _entities.Add(new MeleeEnemy(_screenWidth * 0.50f, _screenHeight * 0.20f));
                _entities.Add(new MeleeEnemy(_screenWidth * 0.60f, _screenHeight * 0.50f));
                _entities.Add(new MeleeEnemy(_screenWidth * 0.50f, _screenHeight * 0.78f));
                _entities.Add(new RangedEnemy(_screenWidth * 0.82f, _screenHeight * 0.25f));
                _entities.Add(new RangedEnemy(_screenWidth * 0.82f, _screenHeight * 0.72f));

                _groundItems.Add(new Weapon("Steel Sword", 260, 200, 18));
                _groundItems.Add(new Armor("Chainmail", 500, 620, 8));
                _groundItems.Add(new Potion("Health Potion", 950, 200, 40));
                break;

            case 3:
                _entities.Add(new BossEnemy(_screenWidth * 0.75f, _screenHeight * 0.45f));

                _groundItems.Add(new Potion("Health Potion", 260, 200, 50));
                _groundItems.Add(new Potion("Health Potion", 260, 600, 50));
                break;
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
    public int GetCurrentLevel()
    {
        return _currentLevel;
    }
    public bool IsVictory()
    {
        return _isVictory;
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