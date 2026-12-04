public sealed class Cutter : Move
{
    public override MoveData Data => new MoveData
    (
        power: 40,
        accuracy: 100,
        powerPoints: 35,
        type: PokeType.Steel,
        name: "Cutter"
    );
}