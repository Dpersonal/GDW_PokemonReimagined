public sealed class Uppercut : Move
{
    public override MoveData Data => new MoveData
    (
        power: 30,
        accuracy: 100,
        powerPoints: 35,
        type: PokeType.Fighting,
        name: "Uppercut",
        description: "" +
        "Deal damage to the enemy with a solid blow to the jaw."
    );
}