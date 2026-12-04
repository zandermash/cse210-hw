
using Raylib_cs;

public abstract class Item
{
    private string _name;
    private float _x;
    private float _y;
    private bool _isPickedUp = false;

    public Item(string name, float x, float y)
    {
        _name = name;
        _x = x;
        _y = y;
    }

    public string GetName()
    {
        return _name;
    }
    public bool IsPickedUp()
    {
        return _isPickedUp;
    }

    public void PickUp()
    {
        _isPickedUp = true;
    }

    public Rectangle GetHitbox()
    {
        return new Rectangle(_x, _y, 24, 24);
    }

    public abstract void Use(Player player);
    public abstract string GetDescription();
}