using System.Dynamic;
using Raylib_cs;

public class Weapon : Item
{
    private int _bonusDamage;

    public Weapon(string name, float x, float y, int bonusDamage)
        : base(name, x, y)
    {
        _bonusDamage = bonusDamage;
    }

    public int GetBonusDamage()
    {
        return _bonusDamage;
    }

    public override void Use(Player player)
    {
        player.EquipWeapon(this);
    }
    public override string GetDescription()
    {
        return $"Iron Sword (+10 DMG)";
    }
}