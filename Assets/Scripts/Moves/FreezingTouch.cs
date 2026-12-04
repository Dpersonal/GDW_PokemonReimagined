public sealed class FreezingTouch : Move
{
    public override MoveData Data => new MoveData
    (
        power: 30,
        accuracy: 100,
        powerPoints: 35,
        type: PokeType.Ice,
        status: Status.Frozen,
        statusAccuracy: 60,
        name: "Freezing Touch",
        description: "" +
        "Deal damage to the enemy, freezing them."
    );
}