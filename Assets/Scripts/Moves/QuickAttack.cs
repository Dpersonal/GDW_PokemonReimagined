
public sealed class QuickAttack : Move
{
    public override MoveData Data => new MoveData
        (
            power: 40,
            accuracy: 100,
            powerPoints: 35,
            priority: 1,
            type: PokeType.Normal,
            name: "Quick Attack",
            description: "A faster attack that deals less damage."
        );
}