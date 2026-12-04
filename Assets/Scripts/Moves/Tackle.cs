
public sealed class Tackle : Move
{

    public override MoveData Data => new MoveData
    (
        power: 40, 
        accuracy: 90, 
        powerPoints: 35, 
        type: PokeType.Normal,
        status: Status.Burned,
        statusAccuracy: 30,
        name: "Tackle",
        description: "" +
        "Deal damage to the enemy. Has a 30% chance to burn."
    );

}