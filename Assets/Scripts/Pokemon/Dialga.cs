
public sealed class Dialga : Pokemon
{
    public Dialga(bool isEnemy = false) : base(isEnemy) { }

    public Dialga(Move[] moves, bool isEnemy = false) : base(moves, isEnemy) { }

    // stats based off of lv50 pikachu
    public override PokeStats Stats => new PokeStats
    (
        type1: PokeType.Poison,
        type2: PokeType.Fairy,
        maxHP: 341,
        name: "Dialga",
        description: "" +
        "A Pokemon with a toxic touch."
    );

}