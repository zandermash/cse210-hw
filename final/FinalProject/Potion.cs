

public class Potion : Item
{
    private int _healAmount;

    public Potion(string name, float x, float y, int healAmount)
        : base(name, x, y)
    {
        _healAmount = healAmount;
    }

    public override void Use(Player player)
    {
        player.Heal(_healAmount);
    }

    public override string GetDescription()
    {
        return $"Health Potion (+30 HP)";
    }
}