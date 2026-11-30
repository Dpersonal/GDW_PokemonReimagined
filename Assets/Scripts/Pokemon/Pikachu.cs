
public sealed class Pikachu : Pokemon
{
    public Pikachu(bool isEnemy = false) : base(isEnemy) { }

    public Pikachu(Move[] moves, bool isEnemy = false) : base(moves, isEnemy) { }

    // stats based off of lv50 pikachu
    public override PokeStats Stats => new PokeStats
    (
        type1: PokeType.Electric,
        type2: PokeType.None,
        maxHP: 211,
        name: "Pikachu"
    );
     
}