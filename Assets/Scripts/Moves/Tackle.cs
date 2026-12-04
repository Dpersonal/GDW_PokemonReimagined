
public sealed class Tackle : Move
{

    public override MoveData Data => new MoveData
    (
        power: 60, 
        accuracy: 90, 
        powerPoints: 35, 
        type: PokeType.Fire,
        status: Status.Burned,
        statusAccuracy: 30,
        name: "Burning Tackle",
        description: "" +
        "Deal damage to the enemy with a wild assault. Has a 30% chance to burn."
    );

}