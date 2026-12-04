public sealed class AllOrNothing : Move
{
    public override MoveData Data => new MoveData
    (
        power: 400,
        accuracy: 5,
        powerPoints: 35,
        type: PokeType.Dragon,
        name: "All Or Nothing",
        description: "" +
        "A last ditch effort to claim victory."
    );
}