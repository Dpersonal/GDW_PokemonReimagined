
public sealed class SludgeSlap : Move
{
    public override MoveData Data => new MoveData
    (
        power: 50,
        accuracy: 100,
        powerPoints: 35,
        type: PokeType.Poison,
        status: Status.Poisoned,
        statusAccuracy: 50,
        name: "Sludge Slap",
        description: "" +
        "Deal damage to the enemy with a wave of ooze. Has a 50% chance to poison."
    );
}