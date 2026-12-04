using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private BattleManager BattleManager;
    private UIManager UIManager;
    private QTEManager QTEManager;
    private bool waitingForInput = false;
    private bool turnInProgress = false;

    private void InitializeBattle()
    {
        // Player Team
        BattleManager.PlayerTeam = new Pokemon[]
        {
            new Reshiram(new Move[] { new Tackle(), new Uppercut(), new DarknessBlast(), new AllOrNothing() }),
            new Dialga(new Move[] { new Miasma(), new SludgeSlap(), new QuickAttack(), new Protect() }),
        };

        BattleManager.ActivePlayerMon = BattleManager.PlayerTeam[0];

        // Enemy Team
        BattleManager.EnemyTeam = new Pokemon[]
        {
            new Zekrom(new Move[] { new QuickAttack(), new HeavensLight(), new Cutter(), new Lullaby() }, true),
            new Palkia(new Move[] { new FreezingTouch(), new QuickAttack(), new Flush(), new Scald() }, true),
        };

        BattleManager.ActiveEnemyMon = BattleManager.EnemyTeam[0];

        waitingForInput = true;
        _ = UIManager.SwitchIn(BattleManager.ActivePlayerMon);
        _ = UIManager.SwitchIn(BattleManager.ActiveEnemyMon, true);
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
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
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
        turnInProgress = true;
        UIManager.SwitchMenu(UIManager.Menu.None);

        float[] playerRNG = new float[] { 1, 1, 1 };
        bool[] required = BattleManager.RequiredRNG(playerChoice);
        if (required.Any((bool b) => b))
        {
            UIManager.PrintText("Quick Time Event! Press SPACE!");
            for (int i = 0; i < required.Length; i++)
            {
                if (required[i])
                {
                    Debug.Log("Controller: Requesting qte");
                    playerRNG[i] = await QTEManager.PerformQTE();
                    Debug.Log($"Controller: Got RNG: {playerRNG[i]}");
                }
                if (i != required.Length - 2)
                {
                    UIManager.PrintText("Again!");
                }
            }
        }
        int enemyChoice = GetEnemyChoice();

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
                        if (action.Effectiveness != Effectiveness.NoEffect)
                        {
                            await UIManager.AttackAnimation(action.PerformedByEnemy);
                        }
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
                    if (action.PerformedByEnemy)
                    {
                        UIManager.UpdatePlayerUI(target);
                        UIManager.UpdatePlayerTooltip(target);
                    }
                    else
                    {
                        UIManager.UpdateEnemyUI(target);
                        UIManager.UpdateEnemyTooltip(target);
                    }
                    await UIManager.PrintTextAsync($"{target} {DebuffString(target.Status)}!");
                    break;
                case BattleAction.ActionType.DebuffCured:
                    if (action.PerformedByEnemy)
                    {
                        UIManager.UpdateEnemyUI(actionOwner);
                        UIManager.UpdateEnemyTooltip(actionOwner);
                    }
                    else
                    {
                        UIManager.UpdatePlayerUI(actionOwner);
                        UIManager.UpdatePlayerTooltip(actionOwner);
                        
                    }
                    Debug.Log("Controller: No longer debuffed");
                    break;
                case BattleAction.ActionType.Switch:
                    if (action.PerformedByEnemy)
                    {
                        UIManager.PrintText($"Enemy sent out {actionOwner}!");
                        await UIManager.SwitchIn(BattleManager.ActiveEnemyMon, action.PerformedByEnemy);
                        UIManager.EnemyBar.HealthPercentage = actionOwner.GetPercentHP();
                    }
                    else
                    {
                        UIManager.PrintText($"Go! {actionOwner}!");
                        await UIManager.SwitchIn(BattleManager.ActivePlayerMon, action.PerformedByEnemy);
                        UIManager.PlayerBar.HealthPercentage = actionOwner.GetPercentHP();
                    }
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
                case BattleAction.ActionType.Protect:
                    await UIManager.PrintTextAsync($"{actionOwner} is protected!");
                    break;
                case BattleAction.ActionType.Died:
                    await UIManager.PrintTextAsync($"{actionOwner} fainted!");
                    await UIManager.SwitchOut(action.PerformedByEnemy);
                    // UImanager.moveoffscreen(performedbyenemy);
                    break;
                case BattleAction.ActionType.BattleWon:
                    Debug.Log("Controller: Battle won");
                    EndScreen.WonBattle = !action.PerformedByEnemy;
                    SceneManager.LoadScene("EndScreen");
                    break;
                case BattleAction.ActionType.RequestSwitch:
                    UIManager.PrintText("Choose a pokemon to switch in");
                    int result = await RequestSelection();
                    action.SwitchResult.SetResult(result);
                    break;
                default: break;
            }
        }

        UIManager.PrintText($"What will {BattleManager.ActivePlayerMon.Stats.Name} do?");
        waitingForInput = true;
        turnInProgress = false;
        UIManager.SwitchMenu(UIManager.Menu.OptionMenu);
    }

    private int GetEnemyChoice()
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
            case Status.Asleep:
                return "fell asleep";
            default:
                return "error";
        }
    }

    public Move GetPlayerMove(int i)
    {
        return BattleManager.ActivePlayerMon.GetMove(i);
    }

    public Pokemon GetPlayerActive()
    {
        return BattleManager.ActivePlayerMon;
    }

    public Pokemon GetEnemyActive()
    {
        return BattleManager.ActiveEnemyMon;
    }

    public Pokemon GetPlayerPokemon(int i)
    {
        return BattleManager.PlayerTeam[i];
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
    // Handles button presses
    private void PressedButton(Button button)
    {
        Debug.Log($"Pressed {button}");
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
                {
                    if (turnInProgress)
                    {
                        requested = (int)button - 4;
                        waitingForInput = false;
                    }
                    else
                        TurnFlow((int)button);
                }
                break;
            case Button.Fight:
                UIManager.SwitchMenu(UIManager.Menu.MoveMenu);
                break;
            case Button.Switch:
                UIManager.SwitchMenu(UIManager.Menu.PokeMenu);
                break;
            case Button.Back:
                UIManager.SwitchMenu(UIManager.Menu.OptionMenu);
                break;
            default:
                Debug.LogWarning($"No functionality found for button {button}");
                break;
        }
    }

    // called by buttons in scene since enum functions dont't work
    public void PressedButton(int i)
    {
        PressedButton((Button)i);
    }

    // function to be called during turn to get a result from player
    // currently only used for switching
    int requested;
    public async Awaitable<int> RequestSelection()
    {
        Debug.Log("Selection request");
        UIManager.SwitchMenu(UIManager.Menu.PokeMenu, false);
        waitingForInput = true;
        while (waitingForInput)
        {
            await Awaitable.NextFrameAsync();
        }
        UIManager.SwitchMenu(UIManager.Menu.None);
        return requested;
    }

    

    public bool MoveIsValid(int i, bool isEnemy = false)
    {
        if (isEnemy)
        {
            if (i < 4) return BattleManager.ActiveEnemyMon.GetMove(i) != null;
            else 
            {
                Pokemon mon = BattleManager.EnemyTeam[i - 4];
                return mon != null && !mon.IsDead && mon != BattleManager.ActiveEnemyMon; 
            }
        }
        else
        {
            if (i < 4) return BattleManager.ActivePlayerMon.GetMove(i) != null;
            else
            {
                Pokemon mon = BattleManager.PlayerTeam[i - 4];
                return mon != null && !mon.IsDead && mon != BattleManager.ActivePlayerMon;
            }
        }
    }

    public void MouseEnterButton(int i)
    {
        if (i < 4)
        {
            Move move = BattleManager.ActivePlayerMon.GetMove(i);
            if (move != null) 
            {
                UIManager.UpdateButtonTooltip(move);
            }
        }
        else
        {
            i = i - 4;
            Pokemon pokemon = BattleManager.PlayerTeam[i];
            if (pokemon != null)
            {
                UIManager.UpdateButtonTooltip(pokemon);
            }
        }
    }

    public void MouseExitButton()
    {
        UIManager.HideButtonTooltip();
    }
}