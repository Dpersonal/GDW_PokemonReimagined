using System;
using UnityEngine;

public class GameController : MonoBehaviour
{
    private BattleManager BattleManager;
    private UIManager UIManager;
    private QTEManager QTEManager;
    private bool waitingForInput = false;

    private void InitializeBattle()
    {
        // Player Team
        BattleManager.PlayerTeam = new Pokemon[]
        {
            new Pikachu(new Move[] { new Tackle(), new DebugMove(), new DebugMove2(), new QuickAttack() }),
            new Pikachu(new Move[] { new Tackle(), new DebugMove(), new DebugMove2(), new QuickAttack() }),
        };

        BattleManager.ActivePlayerMon = BattleManager.PlayerTeam[0];

        // Enemy Team
        BattleManager.EnemyTeam = new Pokemon[]
        {
            new Pikachu(new Move[] { new Tackle(), new DebugMove(), new DebugMove2(), new QuickAttack() }, true),
            new Pikachu(new Move[] { new Tackle(), new DebugMove(), new DebugMove2(), new QuickAttack() }, true),
        };

        BattleManager.ActiveEnemyMon = BattleManager.EnemyTeam[0];

        // UIManager.SwitchActive(Pokemon pokemon, bool IsEnemy = false);
        waitingForInput = true;
    }

    private void Awake()
    {
        BattleManager = GetComponent<BattleManager>();
        UIManager = GetComponent<UIManager>();
        QTEManager = GetComponent<QTEManager>();

    }

    private void Start()
    {
        InitializeBattle();
        TurnFlow(0);
        Debug.Log("This goes when the function waits");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            UIManager.CancelPrint();
        }
    }

    /// <summary>
    /// Performs the turn based on the player's selection. 
    /// 
    /// Sends the move to the battle manager, and performs animations based on the result
    /// </summary>
    private async void TurnFlow(int playerChoice)
    {

        Debug.Log("requesting qte");
        float result1 = await QTEManager.PerformQTE();
        Debug.Log($"Got RNG: {result1}");
        Debug.Log("requesting qte");
        float result2 = await QTEManager.PerformQTE();
        Debug.Log($"Got RNG: {result2}");
        Debug.Log("requesting qte");
        float result3 = await QTEManager.PerformQTE();
        Debug.Log($"Got RNG: {result3}");

        float[] playerRNG = new float[] { result1, result2, result3 };
        int enemyChoice = UnityEngine.Random.Range(0, 6);

        Debug.Log($"Player: {playerChoice} Enemy: {enemyChoice}");
        foreach (BattleAction action in BattleManager.PerformTurn(playerChoice, enemyChoice, playerRNG))
        {
            Debug.Log($"Action: {action.Type}, Enemy did it: {action.PerformedByEnemy}");
            Pokemon actionOwner = action.PerformedByEnemy ? BattleManager.ActiveEnemyMon : BattleManager.ActivePlayerMon;
            Pokemon target = action.PerformedByEnemy ? BattleManager.ActivePlayerMon : BattleManager.ActiveEnemyMon;
            int choice = action.PerformedByEnemy ? enemyChoice : playerChoice;

            switch (action.Type)
            {
                case BattleAction.ActionType.UseMove:
                    await UIManager.PrintTextAsync($"{actionOwner} used {actionOwner.GetMove(choice)}!");
                    break;
                case BattleAction.ActionType.Miss:
                    await UIManager.PrintTextAsync("The move missed!");
                    break;
                case BattleAction.ActionType.Attack:
                    Debug.Log("Controller: Starting Animation!");
                    try
                    {
                        if (action.PerformedByEnemy)
                            await UIManager.PlayerBar.SetHealthAnimatedAsync(target.GetPercentHP());
                        else
                            await UIManager.EnemyBar.SetHealthAnimatedAsync(target.GetPercentHP());
                    }
                    catch (Exception e)
                    {
                        throw e;
                    }
                    Debug.Log("Controller: Finished Animation!");

                    switch (action.Effectiveness)
                    {
                        case Effectiveness.SuperEffective:
                            await UIManager.PrintTextAsync("It was super effective!");
                            break;
                        case Effectiveness.NotEffective:
                            await UIManager.PrintTextAsync("It wasn't very effective...");
                            break;
                        case Effectiveness.NoEffect:
                            await UIManager.PrintTextAsync("The move had no effect.");
                            break;
                    }
                    break;
                case BattleAction.ActionType.Debuff:
                    await UIManager.PrintTextAsync($"{target} {DebuffString(target.Status)}!");
                    break;
                case BattleAction.ActionType.DebuffCured:
                    Debug.Log("Controller: No longer debuffed");
                    break;
                case BattleAction.ActionType.Switch:
                    if (action.PerformedByEnemy)
                        UIManager.EnemyBar.HealthPercentage = actionOwner.GetPercentHP();
                    else
                        UIManager.PlayerBar.HealthPercentage = actionOwner.GetPercentHP();
                    Debug.Log("Controller: Switched pokemon sprite");
                    break;
                case BattleAction.ActionType.DoNothing:
                    await UIManager.PrintTextAsync($"{actionOwner} couldn't move!");
                    break;
                case BattleAction.ActionType.TakeDamage:
                    if (action.PerformedByEnemy)
                        await UIManager.EnemyBar.SetHealthAnimatedAsync(actionOwner.GetPercentHP());
                    else
                        await UIManager.PlayerBar.SetHealthAnimatedAsync(actionOwner.GetPercentHP());
                    break;
                case BattleAction.ActionType.Died:
                    UIManager.PrintText($"{actionOwner} fainted!");
                    // UImanager.moveoffscreen(performedbyenemy);
                    break;
                case BattleAction.ActionType.BattleWon:
                    Debug.Log("Controller: Battle won");
                    break;
                default: break;
            }
        }
    }

    private string DebuffString(Status status)
    {
        switch (status)
        {
            case Status.Burned:
            case Status.Frozen:
            case Status.Paralyzed:
            case Status.Poisoned:
                return $"was {status}";
            case Status.BadlyPoisoned:
                return "was Badly Poisoned";
            case Status.Sleep:
                return "fell asleep";
            default:
                return "error";
        }
    }

    private enum Button
    {
        Move1,
        Move2,
        Move3,
        Move4,
        Pokemon1,
        Pokemon2, 
        Fight,
        Switch,
        Back
    }
    private void PressedButton(Button button)
    {
        if (!waitingForInput) return;
        switch (button)
        {
            case Button.Move1:
            case Button.Move2:
            case Button.Move3:
            case Button.Move4:
            case Button.Pokemon1:
            case Button.Pokemon2:
                TurnFlow((int) button); 
                break;
            case Button.Fight:
                // UIManager: switch to move select menu
                break;
            case Button.Switch:
                // UIManager: switch to pokemon select menu
                break;
            case Button.Back:
                // UIManager: switch to fight/switch menu
                break;
            default:
                Debug.LogWarning($"No functionality found for button {button}");
                break;
        }
    }

    public void PressedButton(int i)
    {
        PressedButton((Button)i);
    }
}