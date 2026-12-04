public sealed class HeavensLight : Move
{
    public override MoveData Data => new MoveData
    (
        power: 90,
        accuracy: 50,
        powerPoints: 35,
        type: PokeType.Electric,
        status: Status.Burned,
        statusAccuracy: 100,
        name: "Heaven's Light"
    );
}