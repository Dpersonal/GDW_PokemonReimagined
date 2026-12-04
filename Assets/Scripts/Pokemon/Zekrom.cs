public sealed class Zekrom : Pokemon
{
    public Zekrom(bool isEnemy = false) : base(isEnemy) { }

    public Zekrom(Move[] moves, bool isEnemy = false) : base(moves, isEnemy) { }

    // stats based off of lv50 Zekrom
    public override PokeStats Stats => new PokeStats
    (
        type1: PokeType.Electric,
        type2: PokeType.Steel,
        maxHP: 341,
        name: "Zekrom",
        description: "" +
        "A resilient Pokemon with a strong offense."
    );

}