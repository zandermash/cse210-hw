using System.Reflection.Metadata.Ecma335;
using Raylib_cs;

public class Armor : Item
{
    private int _damageReduction;

    public Armor(string name, float x, float y, int damageReduction)
        : base (name, x, y)
    {
        _damageReduction = damageReduction;
    }

    public int GetDamageReduction()
    {
        return _damageReduction;
    }

    public override void Use(Player player)
    {
        player.EquipArmor(this);
    }
    public override string GetDescription()
    {
        return $"Leather Armor (-5 DMG)";
    }
}