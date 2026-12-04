
public sealed class QuickAttack : Move
{
    public override MoveData Data => new MoveData
        (
            power: 50,
            accuracy: 100,
            powerPoints: 35,
            priority: 1,
            type: PokeType.Normal,
            name: "Quick Attack",
            description: "" +
            "Deal damage to the enemy swiftly. This move hits before other moves."
        );
}