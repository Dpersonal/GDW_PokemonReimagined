public class Scald : Move
{
    public override MoveData Data => new MoveData
    (
        power: 50,
        accuracy: 100,
        powerPoints: 35,
        type: PokeType.Water,
        status: Status.Burned,
        statusAccuracy: 30,
        name: "Scald"
    );
}