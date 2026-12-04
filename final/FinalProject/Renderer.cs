using System.Collections.Generic;
using Raylib_cs;

public class Renderer
{
    private int _screenWidth;
    private int _screenHeight;

    public Renderer(int screenWidth, int screenHeight)
    {
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
    }

    public void Draw(GameEngine engine)
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(new Color(24, 24, 30, 255));

        DrawMap(engine.GetMap(), engine.IsRoomCleared());
        DrawItems(engine.GetGroundItems());
        DrawEntities(engine.GetEntities(), engine.GetPlayer());
        DrawProjectils(engine.GetProjectiles());
        DrawHud(engine);

        Raylib.EndDrawing();
    }

    private void DrawMap(DungeonMap map, bool isRoomCleared)
    {
        foreach (Rectangle wall in map.GetWalls())
        {
            Raylib.DrawRectangleRec(wall, Color.DarkGray);
        }
    
        Color doorColor = isRoomCleared ? Color.Lime : Color.DarkBrown;
        Raylib.DrawRectangleRec(map.GetExitDoor(), doorColor);
    }

    private void DrawEntities(List<Entity> entities, Player player)
    {
        foreach (Entity entity in entities)
        {
            Rectangle box = entity.GetHitbox();
            Color color = Color.Red;

            if (entity is Player)
            {
                color = player.IsInvincible() ? Color.LightGray : Color.SkyBlue;
            }   
            else if (entity is RangedEnemy)
            {
                color = Color.Purple;
            }

            else if (entity is BossEnemy boss)
            {
                color = Color.Maroon;
            }

            Raylib.DrawRectangleRec(box, color);

            if (entity is Enemy)
            {
                float hpRatio = (float)entity.GetHp() / entity.GetMaxHp();
                Color barColor = (entity is BossEnemy) ? Color.Red : Color.Lime;

                Raylib.DrawRectangle((int)box.X, (int)box.Y - 10, (int)box.Width, 6, Color.DarkGray);
                Raylib.DrawRectangle((int)box.X, (int)box.Y - 10, (int)(box.Width * hpRatio), 6, barColor);
            }
        }
            if (player.IsAttacking())
        {
            Raylib.DrawRectangleRec(player.GetAttackHitbox(), new Color(255, 220, 80, 180));
        }
    }

    private void DrawProjectils(List<Projectile> projectiles)
    {
        foreach (Projectile projectile in projectiles)
        {
            Raylib.DrawCircle((int)projectile.GetX(), (int)projectile.GetY(), projectile.Getradius(), Color.Orange);
        }
    }

    private void DrawHud(GameEngine engine)
    {
        Player player = engine.GetPlayer();
        Raylib.DrawText($"HP: {player.GetHp()}/{player.GetMaxHp()}", 200, 10, 22, Color.White);
        Raylib.DrawText($"ATK: {player.GetTotalAttackPower()}", 50, 10, 22, Color.White);
        Raylib.DrawText("Move: WASD | Attack: Space / Click", 340, 10, 20, Color.LightGray);
        Raylib.DrawText($"Level: {engine.GetCurrentLevel()}", _screenWidth - 140, 10, 22, Color.White);
    
        List<Item> items = player.GetInventory().GetItems();

        for (int i = 0; i < items.Count; i++)
        {
            Item item = items[i];
            int slotX = 50 + (i * 235);
            int slotY = _screenHeight - 30;
    
            bool isEquipped = (item == player.GetEquippedWeapon() || item == player.GetEquippedArmor());
            Color textColor = isEquipped ? Color.Gold : Color.White;
    
            Raylib.DrawText($"[{i + 1}] {item.GetDescription()}", slotX, slotY, 18, textColor);
        }

        if (engine.IsGameOver())
        {
            Raylib.DrawRectangle(0, 0, _screenWidth, _screenHeight, new Color(0, 0, 0, 160));
            Raylib.DrawText("GAME OVER", (_screenWidth/ 2) - 125, (_screenHeight / 2) - 25, 44, Color.Red);
        }
        else if (engine.IsVictory())
        {
            Raylib.DrawRectangle(0, 0, _screenWidth, _screenHeight, new Color(0, 0, 0, 180));
            Raylib.DrawText("VICTORY!", (_screenWidth / 2) - 135, (_screenHeight / 2) - 40, 56, Color.Gold);
            Raylib.DrawText("You cleared the dungeon!", (_screenWidth / 2) - 145, (_screenHeight / 2) + 30, 24, Color.White);
        }
    }

    private void DrawItems(List<Item> items)
    {
        foreach (Item item in items)
        {
            Color color = Color.White;

            if (item is Weapon)
            {
                color = Color.Yellow;
            }
            if (item is Armor)
            {
                color = Color.Blue;
            }
            if (item is Potion)
            {
                color = Color.Red;
            }

            Raylib.DrawRectangleRec(item.GetHitbox(), color);
        }
    }
}