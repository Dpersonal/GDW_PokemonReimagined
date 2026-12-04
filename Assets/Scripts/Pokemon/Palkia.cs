
public sealed class Palkia : Pokemon
{
    public Palkia(bool isEnemy = false) : base(isEnemy) { }

    public Palkia(Move[] moves, bool isEnemy = false) : base(moves, isEnemy) { }

    // stats based off of lv50 pikachu
    public override PokeStats Stats => new PokeStats
    (
        type1: PokeType.Water,
        type2: PokeType.Ice,
        maxHP: 341,
        name: "Palkia",
        description: "" +
        "A Pokemon with freezing abilities."
    );

}