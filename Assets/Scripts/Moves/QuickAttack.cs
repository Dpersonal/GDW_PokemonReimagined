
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
            description: "it's an attack that goes fast or smth"
        );
}