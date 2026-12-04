
using System.Collections.Generic;

public sealed class Miasma : Move
{
    public override MoveData Data => new MoveData
    (
        power: 0,
        accuracy: 100,
        powerPoints: 35,
        type: PokeType.Poison,
        status: Status.Poisoned,
        statusAccuracy: 100,
        name: "Miasma",
        description: "" +
        "Poisons the enemy, guaranteed."
    );

    public override IEnumerable<BattleAction> GetActions(Pokemon target, bool statusHit)
    {
        if (Data.Status != Status.None && statusHit)
        {
            if (CanDebuff(target, Data.Status))
                yield return Debuff(target, Data.Status);
        }
        yield break;
    }
}