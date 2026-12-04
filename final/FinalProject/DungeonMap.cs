using System.Collections.Generic;
using Raylib_cs;

public class DungeonMap
{
    private List<Rectangle> _walls = new List<Rectangle>();
    private Rectangle _exitDoor;
    private int _currentLevel = 1;
    private int _mapWidth;
    private int _mapHeight;

    public DungeonMap(int mapWidth, int mapHeight)
    {
        _mapWidth = mapWidth;
        _mapHeight = mapHeight;
        LoadLevel(1);
    }

    public void LoadLevel(int levelNumber)
    {
        _currentLevel = levelNumber;
        _walls.Clear();


        int thickness = 40;
        _walls.Add(new Rectangle(0, 0, _mapWidth, thickness));                     
        _walls.Add(new Rectangle(0, _mapHeight - thickness, _mapWidth, thickness));
        _walls.Add(new Rectangle(0, 0, thickness, _mapHeight));                     
        _walls.Add(new Rectangle(_mapWidth - thickness, 0, thickness, _mapHeight));  


        _walls.Add(new Rectangle(_mapWidth * 0.30f, _mapHeight * 0.25f, 60, _mapHeight * 0.38f));
        _walls.Add(new Rectangle(_mapWidth * 0.58f, _mapHeight * 0.40f, _mapWidth * 0.16f, 60));

        _exitDoor = new Rectangle(_mapWidth - thickness - 40, (_mapHeight / 2f) - 50, 40, 100);
    }

    public bool IsCollidingWithWall(Rectangle hitbox)
    {
        foreach (Rectangle wall in _walls)
        {
            if (Raylib.CheckCollisionRecs(hitbox, wall))
            {
                return true;
            }
        }
        return false;
    }

    public List<Rectangle> GetWalls() => _walls;
    public Rectangle GetExitDoor() => _exitDoor;
    public int GetCurrentLevel() => _currentLevel;
}