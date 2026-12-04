
public sealed class Tackle : Move
{

    public override MoveData Data => new MoveData
    (
        power: 40,
        accuracy: 90,
        powerPoints: 35,
        type: PokeType.Normal,
        status: Status.Burned,
        name: "Tackle",
        description: "Attempt to ram into and knock over the opposing enemy"
    );

}