using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    // The entire Type Matchup Chart
    // [Attacking, Defending]
    private static readonly float[,] Matchup =
    {
        // N/A   NO    GR    FI    WA    EL    BU    FL    RO    PO    GD    IC    FT    PS    GH    DR    DA    ST    FA
        {  1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1    },// N/A
        {  1,    1,    1,    1,    1,    1,    1,    1,    0.5f, 1,    1,    1,    1,    1,    0f,   1,    1,    0.5f, 1    },// NO
        {  1,    1,    0.5f, 0.5f, 2f,   1,    0.5f, 0.5f, 2f,   0.5f, 2f,   1,    1,    1,    1,    0.5f, 1,    0.5f, 1    },// GR
        {  1,    1,    2f,   0.5f, 0.5f, 1,    2f,   1,    0.5f, 1,    1,    2f,   1,    1,    1,    0.5f, 1,    2f,   1    },// FI
        {  1,    1,    0.5f, 2f,   0.5f, 1,    1,    1,    2f,   1,    2f,   1,    1,    1,    1,    0.5f, 1,    1,    1    },// WA
        {  1,    1,    0.5f, 1,    2f,   0.5f, 1,    2f,   1,    1,    0f,   1,    1,    1,    1,    0.5f, 1,    1,    1    },// EL
        {  1,    1,    2f,   0.5f, 1,    1,    1,    0.5f, 1,    0.5f, 1,    1,    0.5f, 2f,   0.5f, 1,    2f,   0.5f, 0.5f },// BU
        {  1,    1,    2f,   1,    1,    0.5f, 2f,   1,    0.5f, 1,    1,    1,    2f,   1,    1,    1,    1,    0.5f, 1    },// FL
        {  1,    1,    1,    2f,   1,    1,    2f,   2f,   1,    1,    0.5f, 2f,   0.5f, 1,    1,    1,    1,    0.5f, 1    },// RO
        {  1,    1,    2f,   1,    1,    1,    1,    1,    0.5f, 0.5f, 0.5f, 1,    1,    1,    0.5f, 1,    1,    0f,   2f   },// PO
        {  1,    1,    0.5f, 2f,   1,    2f,   0.5f, 0f,   2f,   2f,   1,    1,    1,    1,    1,    1,    1,    2f,   1    },// GD
        {  1,    1,    2f,   0.5f, 0.5f, 1,    1,    2f,   1,    1,    2f,   0.5f, 1,    1,    1,    2f,   1,    0.5f, 1    },// IC
        {  1,    2f,   1,    1,    1,    1,    0.5f, 0.5f, 2f,   0.5f, 1,    2f,   1,    0.5f, 0f,   1,    2f,   2f,   0.5f },// FT
        {  1,    1,    1,    1,    1,    1,    1,    1,    1,    2f,   1,    1,    2f,   0.5f, 1,    1,    0f,   0.5f, 1    },// PS
        {  1,    0f,   1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    2f,   2f,   1,    0.5f, 1,    1    },// GH
        {  1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    2f,   1,    0.5f, 0f   },// DR
        {  1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    1,    0.5f, 2f,   2f,   1,    0.5f, 1,    0.5f },// DA
        {  1,    1,    1,    0.5f, 0.5f, 0.5f, 1,    1,    2f,   1,    1,    2f,   1,    1,    1,    1,    1,    0.5f, 2f   },// ST
        {  1,    1,    1,    0.5f, 1,    1,    1,    1,    1,    1,    1,    1,    2f,   1,    1,    2f,   2f,   0.5f, 1    },// FA
    };

    private static readonly int SkipTurnChance = 25;
    private static readonly float BurnDamage = 0.0625f;
    private static readonly float PoisonDamage = 0.125f;



    /// <summary>
    /// Gets the effectiveness of one type on another type from the type matchup chart.
    /// </summary>
    public float GetEffectiveness(PokeType attacking,  PokeType defending)
    {
        return Matchup[(int)attacking, (int)defending];
    }


    /// <summary>
    /// Calculates damage of a move using a formula. (move power * move effectiveness currently) <br></br>
    /// <c>effectiveness</c> returns the type matchup multiplier, which can be used to check if the move was super effective.
    /// </summary>
    public int CalculateDamage(Move move, Pokemon pokeAtk, Pokemon pokeDef, out float effectiveness)
    {
        Move.MoveData moveData = move.Data;
        Pokemon.PokeStats statsAtk = pokeAtk.Stats;
        Pokemon.PokeStats statsDef = pokeDef.Stats;

        // effectiveness on type1 * effectiveness on type2
        float typeMultiplier = GetEffectiveness(moveData.Type, statsDef.Type1) * GetEffectiveness(moveData.Type, statsDef.Type2);
        typeMultiplier = (float)Math.Round(typeMultiplier * 10) / 10;
        effectiveness = typeMultiplier; 

        return (int)(moveData.Power * typeMultiplier);
    }

    


    // ------------- Pokemon Teams --------------
    private Pokemon[] _playerTeam = new Pokemon[] { null, null, null, null, null, null };
    public Pokemon[] PlayerTeam
    {
        get { return _playerTeam; }
        set 
        {
            if (value.Length > 6)
            {
                throw new ArgumentException("Pokemon Team may not exceed 6 Pokemon");
            }
            for (int i = 0; i < value.Length; i++)
            {
                _playerTeam[i] = value[i];
            }
        }
    }

    public Pokemon ActivePlayerMon { get; set; }

    public void AddToPlayerTeam(Pokemon pokemon, int i)
    {
        if (i > 5 || i < 0) throw new ArgumentOutOfRangeException($"Invalid team slot: {i}");

        PlayerTeam[i] = pokemon;
    }


    private Pokemon[] _enemyTeam = new Pokemon[] { null, null, null, null, null, null };
    public Pokemon[] EnemyTeam
    {
        get{ return _enemyTeam; }
        set 
        {
            if (value.Length > 6)
            {
                throw new ArgumentException("Pokemon Team may not exceed 6 Pokemon");
            }
            for (int i = 0; i < value.Length; i++)
            {
                _enemyTeam[i] = value[i];
            }
        }
    }

    public Pokemon ActiveEnemyMon { get; set; }

    public void AddToEnemyTeam(Pokemon pokemon, int i)
    {
        if (i > 5 || i < 0) throw new ArgumentOutOfRangeException($"Invalid team slot: {i}");

        EnemyTeam[i] = pokemon;
    }
    // -----------------------------------------

    
    // If this were a bigger project, this method would return a dictionary for cases where more rng calls
    // would be situationally needed to make finding the requested rng result easier 
    // but in this case we only need 3 max so an array is fine
    public bool[] RequiredRNG(int moveChoice)
    {
        bool[] required = new bool[] { false, false, false };

        if (moveChoice > 3) return required; // return if a move was not selected

        int[] acc = ActivePlayerMon.GetMove(moveChoice).GetAccuracy();
        for(int i = 0; i < acc.Length; i++)
        {
            if (acc[i] < 100) required[i] = true;
        }

        if (ActivePlayerMon.Status == Status.Paralyzed || ActivePlayerMon.Status == Status.Frozen)
            required[2] = true;

        return required;
    }

    // for when a turn should be skipped but not because of status
    private bool PlayerSkipTurn = false;
    private bool EnemySkipTurn = false;

    // simplified version since moves will only have two rng rolls
    // can be improved if needed
    // GameController will call this method and perform appropriate animations as it recieves BattleActions
    public IEnumerable<BattleAction> PerformTurn(int playerChoice, int enemyChoice, float[] playerRNG)
    {
        // choice -1 = skipped turn due to status
        // start of turn I couldn't be bothered to put in a new method
        if (playerChoice > 3)
        {
            Debug.Log("Switching player mon");
            yield return Switch(playerChoice - 4);
        }
        if (enemyChoice > 3)
        {
            Debug.Log("Switching enemy mon");
            yield return Switch(enemyChoice - 4, true);
        }
        // massive nested if statements im sorry
        Debug.Log("Starting player turn");
        ActivePlayerMon.Protected = false;
        if (playerChoice < 4)
        {
            if (ActivePlayerMon.Status == Status.Asleep || ActivePlayerMon.Status == Status.Frozen)
            {
                if(ActivePlayerMon.FreezeAndSleepCounter <= 0)
                {
                    ActivePlayerMon.Status = Status.None;
                    yield return new BattleAction(BattleAction.ActionType.DebuffCured, performedByEnemy: false);
                }
                else if(ActivePlayerMon.Status == Status.Frozen)
                {
                    float f = playerRNG[2];
                    if (UnityEngine.Random.value < CalculateProbability(f, SkipTurnChance))
                    {
                        ActivePlayerMon.FreezeAndSleepCounter--;
                        playerChoice = -1;
                    }
                    else
                    {
                        ActivePlayerMon.Status = Status.None;
                        yield return new BattleAction(BattleAction.ActionType.DebuffCured, performedByEnemy: false);
                    }
                }
                else
                {
                    ActivePlayerMon.FreezeAndSleepCounter--;
                    playerChoice = -1;
                }
            } 
            else if (ActivePlayerMon.Status == Status.Paralyzed)
            {
                float f = playerRNG[2];
                if (UnityEngine.Random.value < CalculateProbability(f, SkipTurnChance))
                {
                    playerChoice = -1;
                }
                else
                {
                    ActivePlayerMon.Status = Status.None; 
                    yield return new BattleAction(BattleAction.ActionType.DebuffCured, performedByEnemy: false);
                }
            }
        }
        Debug.Log("Starting enemy turn");
        ActiveEnemyMon.Protected = false;
        if (enemyChoice < 4)
        {
            if (ActiveEnemyMon.Status == Status.Asleep || ActiveEnemyMon.Status == Status.Frozen)
            {
                if (ActiveEnemyMon.FreezeAndSleepCounter <= 0)
                {
                    ActiveEnemyMon.Status = Status.None;
                    yield return new BattleAction(BattleAction.ActionType.DebuffCured, performedByEnemy: true);
                }
                else if (ActiveEnemyMon.Status == Status.Frozen)
                {
                    if (UnityEngine.Random.value < SkipTurnChance / 100f)
                    { 
                        ActiveEnemyMon.FreezeAndSleepCounter--;
                        enemyChoice = -1;
                    }
                    else
                    {
                        ActiveEnemyMon.Status = Status.None; 
                        yield return new BattleAction(BattleAction.ActionType.DebuffCured, performedByEnemy: true);
                    }
                }
                else
                {
                    ActiveEnemyMon.FreezeAndSleepCounter--;
                    enemyChoice = -1;
                }
            }
            else if (ActiveEnemyMon.Status == Status.Paralyzed)
            {
                if (UnityEngine.Random.value < SkipTurnChance / 100f)
                {
                    enemyChoice = -1;
                }
                else
                {
                    ActiveEnemyMon.Status = Status.None;
                    yield return new BattleAction(BattleAction.ActionType.DebuffCured, performedByEnemy: true);
                }
            }
        }


        bool playerMovesFirst = true; // check which move priority is higher, or pokemon speed if they are equal.
        if(playerChoice < 4 && playerChoice >= 0 && enemyChoice < 4 && enemyChoice >= 0)
        {
            playerMovesFirst = ActivePlayerMon.GetMove(playerChoice).Data.Priority >= ActiveEnemyMon.GetMove(enemyChoice).Data.Priority;
        }


        if(playerMovesFirst)
        {
            Debug.Log("Player goes first");
            foreach (BattleAction action in PlayerMovesFirst(playerChoice, enemyChoice, playerRNG))
            {
                yield return action;
            }
        }
        else
        {
            Debug.Log("Enemy goes first");
            foreach (BattleAction action in EnemyMovesFirst(playerChoice, enemyChoice, playerRNG))
            {
                yield return action;
            }
        }

        Debug.Log("Ending enemy turn");
        foreach (BattleAction action in EndTurn(ActiveEnemyMon))
        {
            yield return action;
        }
        Debug.Log("Ending player turn");
        foreach (BattleAction action in EndTurn(ActivePlayerMon)) 
        {
            yield return action;
        }
        PlayerSkipTurn = false;
        EnemySkipTurn = false;

        yield break;
    }

    private BattleAction Switch(int i, bool isEnemy = false)
    {
        if (isEnemy)
        {
            if (EnemyTeam[i] != null) 
                ActiveEnemyMon = EnemyTeam[i];
        } 
        else
        {
            if (PlayerTeam[i] != null)
                ActivePlayerMon = PlayerTeam[i];
        }
        return new BattleAction(BattleAction.ActionType.Switch, performedByEnemy: isEnemy);
    }

    private BattleAction Switch(Pokemon pokemon, bool isEnemy = false) 
    {
        if (isEnemy)
        {
            if (EnemyTeam.Contains(pokemon))
                ActiveEnemyMon = pokemon;
        }
        else
        {
            if (PlayerTeam.Contains(pokemon))
                ActivePlayerMon = pokemon;
        }
        return new BattleAction(BattleAction.ActionType.Switch, performedByEnemy: isEnemy);
    }

    private IEnumerable<BattleAction> DeathCheck(bool isEnemy = false)
    {
        Pokemon pokemon = (isEnemy? ActiveEnemyMon : ActivePlayerMon);
        if (pokemon.IsDead) 
        {
            Debug.Log($"{pokemon.Stats.Name} died");
            yield return new BattleAction(BattleAction.ActionType.Died, performedByEnemy: isEnemy);
            if (WinCheck(!isEnemy))
            {
                Debug.Log("Battle over");
                yield return new BattleAction(BattleAction.ActionType.BattleWon, performedByEnemy: !isEnemy);
            }
            else
            {
                Debug.Log("Switching mon");
                if (isEnemy)
                {
                    Pokemon switchIn = (isEnemy ? EnemyTeam : PlayerTeam).First((Pokemon mon) => !mon.IsDead);
                    EnemySkipTurn = true;
                    yield return Switch(switchIn, isEnemy);
                }
                else
                {
                    SwitchResult result = new SwitchResult();
                    yield return new BattleAction(BattleAction.ActionType.RequestSwitch, result: result);
                    int switchIn = result.Result;
                    Debug.Log(switchIn);
                    PlayerSkipTurn = true;
                    yield return Switch(switchIn, isEnemy);
                }
            }
        }

    }

   

    private bool WinCheck(bool isEnemy)
    {
        // return false if there is anyone on the team still alive
        bool win = true;
        if (isEnemy)
        {
            // if player team all dead, enemy wins
            foreach (Pokemon mon in PlayerTeam)
            {
                if (mon != null && !mon.IsDead) win = false;
            }
        }
        else
        {
            // if enemy team all dead, player wins
            foreach (Pokemon mon in EnemyTeam)
            {
                if (mon != null && !mon.IsDead) win = false;
            }
        }
        return win;
    }

    

    public IEnumerable<BattleAction> EndTurn(Pokemon pokemon)
    {
        if (pokemon.IsDead) yield break;

        if (pokemon.Status == Status.Burned)
        {
            pokemon.ModifyHP((int)(pokemon.Stats.MaxHP * BurnDamage));
            yield return new BattleAction(BattleAction.ActionType.TakeDamage, performedByEnemy: pokemon.IsEnemy);
        }
        if (pokemon.Status == Status.Poisoned)
        {
            pokemon.ModifyHP((int)(pokemon.Stats.MaxHP * PoisonDamage));
            yield return new BattleAction(BattleAction.ActionType.TakeDamage, performedByEnemy: pokemon.IsEnemy);
        }
        if (pokemon.Status == Status.BadlyPoisoned)
        {
            pokemon.ModifyHP((int)(pokemon.Stats.MaxHP * (pokemon.BadPoisonCounter / 16f)));
            pokemon.BadPoisonCounter++;
            yield return new BattleAction(BattleAction.ActionType.TakeDamage, performedByEnemy: pokemon.IsEnemy);
        }

        foreach (BattleAction action in DeathCheck(pokemon.IsEnemy))
        {
            yield return action;
        }
    }

    private IEnumerable<BattleAction> PlayerMovesFirst(int playerChoice, int enemyChoice, float[] playerRNG)
    {
        if(playerChoice < 0)
        {
            Debug.Log("Did nothing");
            yield return new BattleAction(BattleAction.ActionType.DoNothing, performedByEnemy: false);
        }
        else if (playerChoice < 4 && !PlayerSkipTurn)
        {
            Move playerMove = ActivePlayerMon.GetMove(playerChoice);
            Queue<bool> playerRNGresult = new Queue<bool>();
            for (int i = 0; i < playerMove.GetAccuracy().Length; i++)
            {
                if (playerMove.GetAccuracy(i) == 100)
                {
                    playerRNGresult.Enqueue(true);
                }
                else
                {
                    float probability = CalculateProbability(playerRNG[i], playerMove.GetAccuracy(i));
                    Debug.Log($"Probability {i}: {probability}");
                    if (UnityEngine.Random.value <= probability) playerRNGresult.Enqueue(true);
                    else playerRNGresult.Enqueue(false);
                }
            }
            foreach (BattleAction action in PerformMove(playerMove, ActiveEnemyMon, playerRNGresult))
            {
                yield return action;
            }
        }
        if (enemyChoice < 0)
        {
            Debug.Log("Did nothing");
            yield return new BattleAction(BattleAction.ActionType.DoNothing, performedByEnemy: true);
        }
        else if (enemyChoice < 4 && !EnemySkipTurn)
        {
            Move enemyMove = ActiveEnemyMon.GetMove(enemyChoice);
            Queue<bool> enemyRNGresult = new Queue<bool>();
            for (int i = 0; i < enemyMove.GetAccuracy().Length; i++)
            {
                if (enemyMove.GetAccuracy(i) == 100)
                {
                    enemyRNGresult.Enqueue(true);
                }
                else
                {
                    float probability = enemyMove.GetAccuracy(i) / 100f;
                    if (UnityEngine.Random.value <= probability) enemyRNGresult.Enqueue(true);
                    else enemyRNGresult.Enqueue(false);
                }
            }
            foreach (BattleAction action in PerformMove(enemyMove, ActivePlayerMon, enemyRNGresult))
            {
                yield return action;
            }
        }
    }

    private IEnumerable<BattleAction> EnemyMovesFirst(int playerChoice, int enemyChoice, float[] playerRNG)
    {
        if (enemyChoice < 0)
        {
            Debug.Log("Did nothing");
            yield return new BattleAction(BattleAction.ActionType.DoNothing, performedByEnemy: true);
        }
        else if (enemyChoice < 4 && !EnemySkipTurn)
        {
            Move enemyMove = ActiveEnemyMon.GetMove(enemyChoice);
            Queue<bool> enemyRNGresult = new Queue<bool>();
            for (int i = 0; i < enemyMove.GetAccuracy().Length; i++)
            {
                if (enemyMove.GetAccuracy(i) == 100)
                {
                    enemyRNGresult.Enqueue(true);
                }
                else
                {
                    float probability = enemyMove.GetAccuracy(i) / 100f;
                    if (UnityEngine.Random.value <= probability) enemyRNGresult.Enqueue(true);
                    else enemyRNGresult.Enqueue(false);
                }
            }
            foreach (BattleAction action in PerformMove(enemyMove, ActivePlayerMon, enemyRNGresult))
            {
                yield return action;
            }
        }

        if (playerChoice < 0)
        {
            Debug.Log("Did nothing");
            yield return new BattleAction(BattleAction.ActionType.DoNothing, performedByEnemy: false);
        }
        else if (playerChoice < 4 && !PlayerSkipTurn)
        {
            Move playerMove = ActivePlayerMon.GetMove(playerChoice);
            Queue<bool> playerRNGresult = new Queue<bool>();
            for (int i = 0; i < playerMove.GetAccuracy().Length; i++)
            {
                if (playerMove.GetAccuracy(i) == 100)
                {
                    playerRNGresult.Enqueue(true);
                }
                else
                {
                    float probability = CalculateProbability(playerRNG[i], playerMove.GetAccuracy(i));
                    Debug.Log($"Probability {i}: {probability}");
                    if (UnityEngine.Random.value <= probability) playerRNGresult.Enqueue(true);
                    else playerRNGresult.Enqueue(false);
                }
            }
            foreach (BattleAction action in PerformMove(playerMove, ActiveEnemyMon, playerRNGresult))
            {
                yield return action;
            }
        }
    }

    private IEnumerable<BattleAction> PerformMove(Move move, Pokemon target, Queue<bool> RNGresult)
    {
        if (target.IsDead || move.Owner.IsDead) yield break;
        // do player move if hit, else return miss action
        Debug.Log("Performing move");
        yield return new BattleAction(BattleAction.ActionType.UseMove, performedByEnemy: move.Owner.IsEnemy);
        if (RNGresult.Dequeue())
        {
            Debug.Log("Move Hit!");
            foreach (BattleAction action in move.GetActions(target, RNGresult.Dequeue())) // perform move
            {
                yield return action;
            }
        }
        else
        {
            Debug.Log("Move Missed!");
            yield return new BattleAction(BattleAction.ActionType.Miss);
        }
        // Check if the move killed and stuff
        foreach(BattleAction action in DeathCheck(target.IsEnemy))
        {
            yield return action;
        }
    }

    /// <summary>
    /// Calculates the probability of rng succeeding based on the chance of the event and the performance of the qte. <br></br>
    /// x is a value from 0 to 1, accruacy is a value from 0 to 100. Accuracy is converted to a
    /// range of 5 to 0, x is raised to the power of that value. The result is returned.
    /// </summary>
    private float CalculateProbability(float x, float accuracy)
    {
        float a = 5f - (accuracy / 100f * 5f); // Accuracy converted from 0-100 to 5-0
        return Mathf.Pow(x, a);
    }

}

public readonly struct BattleAction
{
    public enum ActionType
    {
        UseMove,
        Miss,
        Attack,
        Debuff, 
        DebuffCured,
        Switch,
        DoNothing,
        TakeDamage,
        Died,
        BattleWon,
        RequestSwitch,
        Protect
    }
    public Effectiveness Effectiveness { get; }
    public ActionType Type { get; }
    public bool PerformedByEnemy { get; }
    public SwitchResult SwitchResult { get; }

    public BattleAction(ActionType type, Effectiveness effectiveness = Effectiveness.Default, bool performedByEnemy = false)
    {
        Type = type;
        Effectiveness = effectiveness;
        PerformedByEnemy = performedByEnemy;
        SwitchResult = null;
    }

    public BattleAction(ActionType type, SwitchResult result, Effectiveness effectiveness = Effectiveness.Default, bool performedByEnemy = false) 
        : this(type, effectiveness, performedByEnemy)
    {
        SwitchResult = result;
    }
}

public class SwitchResult
{
    public int Result { get; set; }
    public SwitchResult(int result = 0)
    {
        Result = result;
    }
    public void SetResult(int result)
    {
        Result = result;
    }
}

public enum Effectiveness
{
    Default,
    SuperEffective,
    NotEffective,
    NoEffect
}

// Pokemon types
public enum PokeType
{
    None,
    Normal,
    Grass,
    Fire,
    Water,
    Electric,
    Bug,
    Flying,
    Rock,
    Poison,
    Ground,
    Ice,
    Fighting,
    Psychic,
    Ghost,
    Dragon,
    Dark,
    Steel,
    Fairy
}

// Status effects
public enum Status
{
    None,
    Burned,
    Frozen,
    Paralyzed,
    Poisoned,
    BadlyPoisoned,
    Asleep
}


