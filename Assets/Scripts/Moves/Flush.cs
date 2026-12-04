public sealed class Flush : Move
{
    public override MoveData Data => new MoveData
    (
        power: 70,
        accuracy: 70,
        powerPoints: 35,
        type: PokeType.Water,
        name: "Flush"
    );
}