
public sealed class DarknessBlast : Move
{
    public override MoveData Data => new MoveData
        (
            power: 120,
            accuracy: 30,
            powerPoints: 35,
            type: PokeType.Dark,
            name: "Darkness Blast",
            description: "" +
            "Deal damage with an all-out blast that may likely miss."
        );
}