using System.Collections.Generic;

public sealed class Lullaby : Move
{
    public override MoveData Data => new MoveData
    (
        power: 0,
        accuracy: 30,
        powerPoints: 35,
        type: PokeType.Normal,
        status: Status.Asleep,
        statusAccuracy: 100,
        name: "Lullaby"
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