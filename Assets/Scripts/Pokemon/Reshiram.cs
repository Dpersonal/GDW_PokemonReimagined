
public sealed class Reshiram : Pokemon
{
    public Reshiram(bool isEnemy = false) : base(isEnemy) { }

    public Reshiram(Move[] moves, bool isEnemy = false) : base(moves, isEnemy) { }

    // stats based off of lv50 Reshiram
    public override PokeStats Stats => new PokeStats
    (
        type1: PokeType.Fire,
        type2: PokeType.Dark,
        maxHP: 341,
        name: "Reshiram",
        description: "" +
        "A Pokemon with wild, destructive power."
    );

}