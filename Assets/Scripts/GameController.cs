using System;
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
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
        UIManager.SwitchMenu(UIManager.Menu.OptionMenu);
        UIManager.PrintText($"What will {BattleManager.ActivePlayerMon.Stats.Name} do?");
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
        waitingForInput = false;
        UIManager.SwitchMenu(UIManager.Menu.None);
        // UIManager: hide all menu

        float[] playerRNG = new float[] { 1, 1, 1 };
        bool[] required = BattleManager.RequiredRNG(playerChoice);
        if (required.Any((bool b) => b)) UIManager.PrintText("Get Ready!");
        for (int i = 0; i < required.Length; i++)
        {
            if (required[i])
            {
                Debug.Log("Controller: Requesting qte");
                playerRNG[i] = await QTEManager.PerformQTE();
                Debug.Log($"Controller: Got RNG: {playerRNG[i]}");
            }
        }
        int enemyChoice = GetEnemyMove();

        Debug.Log($"Controller: Player: {playerChoice} Enemy: {enemyChoice}");
        foreach (BattleAction action in BattleManager.PerformTurn(playerChoice, enemyChoice, playerRNG))
        {
            Debug.Log($"Controller: Action: {action.Type}, Enemy did it: {action.PerformedByEnemy}");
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
                    await UIManager.PrintTextAsync($"{actionOwner} fainted!");
                    // UImanager.moveoffscreen(performedbyenemy);
                    break;
                case BattleAction.ActionType.BattleWon:
                    Debug.Log("Controller: Battle won");
                    break;
                default: break;
            }
        }

        UIManager.PrintText($"What will {BattleManager.ActivePlayerMon.Stats.Name} do?");
        waitingForInput = true;
        UIManager.SwitchMenu(UIManager.Menu.OptionMenu);
    }

    private int GetEnemyMove()
    {
        int move = UnityEngine.Random.Range(0, 6);
        while (!MoveIsValid(move, true))
        {
            move = UnityEngine.Random.Range(0, 6);
        }
        return move;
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
                if (MoveIsValid((int)button))
                    TurnFlow((int) button); 
                break;
            case Button.Fight:
                UIManager.SwitchMenu(UIManager.Menu.MoveMenu);
                break;
            case Button.Switch:
                // UIManager: switch to pokemon select menu
                break;
            case Button.Back:
                UIManager.SwitchMenu(UIManager.Menu.OptionMenu);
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

    public bool MoveIsValid(int i, bool isEnemy = false)
    {
        if (isEnemy)
        {
            if (i < 4) return BattleManager.ActiveEnemyMon.GetMove(i) != null;
            else return BattleManager.EnemyTeam[i] != null && !BattleManager.EnemyTeam[i].IsDead;
        }
        else
        {
            if (i < 4) return BattleManager.ActivePlayerMon.GetMove(i) != null;
            else return BattleManager.PlayerTeam[i] != null && !BattleManager.PlayerTeam[i].IsDead;
        }
    }

    public void MouseEnterButton(int i)
    {
        Move move = BattleManager.ActivePlayerMon.GetMove(i);
        if (move != null) // dont't call if there is no move here
        {
            UIManager.UpdateDescriptionText(move.Data + "\n\n" + move.Data.moveDescription);
            // UIManager.SetMoveDescription(move);
        }
    }

    public void MouseExitButton()
    {
        //blank = nothing
        UIManager.UpdateDescriptionText("");
        // UIManager.ClearMoveDescription();
    }
}