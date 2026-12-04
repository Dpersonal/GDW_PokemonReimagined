using System.Collections.Generic;

public sealed class Protect : Move
{
    public override MoveData Data => new MoveData
    (
        power: 0,
        accuracy: 50,
        powerPoints: 35,
        type: PokeType.Normal,
        priority: 10,
        name: "Protect",
        description: "" +
        "50% to take no damage from attacks this turn."
    );

    public override IEnumerable<BattleAction> GetActions(Pokemon target, bool statusHit)
    {
        Owner.Protected = true;
        yield return new BattleAction(BattleAction.ActionType.Protect, performedByEnemy: Owner.IsEnemy);
        yield break;
    }
}