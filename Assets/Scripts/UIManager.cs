using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{

    // ---------- Sprite loader ----------

    public static Dictionary<string, Sprite> PokemonSpriteLookup {  get; private set; }
    public static Dictionary<string, Sprite> StatusSpriteLookup { get; private set; }
    public static Dictionary<string, Sprite> TypeSpriteLookup { get; private set; }
    public static string Idle = "_Idle", Attack = "_Attack", TakeDamage = "_Take_Damage";

    private void Awake()
    {
        Sprite[] pokeSprites = Resources.LoadAll<Sprite>("Pokemon");
        Sprite[] statusSprites = Resources.LoadAll<Sprite>("StatusEffects");
        Sprite[] typeSprites = Resources.LoadAll<Sprite>("Types");


        PokemonSpriteLookup = new Dictionary<string, Sprite>();
        StatusSpriteLookup = new Dictionary<string, Sprite>();
        TypeSpriteLookup = new Dictionary<string, Sprite>();

        foreach (Sprite sprite in pokeSprites)
        {
            PokemonSpriteLookup.Add(sprite.name, sprite);
        }
        foreach (Sprite sprite in statusSprites)
        {
            StatusSpriteLookup.Add(sprite.name, sprite);
        }
        foreach (Sprite sprite in typeSprites)
        {
            TypeSpriteLookup.Add(sprite.name, sprite);
        }
    }

    // ---------- Initialization ----------
    GameController gameController;
    [Header("Sounds")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip hitSound;

    private void Start()
    {
        gameController = GetComponent<GameController>();
        AnimationInitialization();
        UIInitialization();
    }

    // ---------- Pokemon UI ----------

    [Header("Pokemon UI")]
    public HealthBar PlayerBar;
    public HealthBar EnemyBar;
    private GameObject[] playerUI, enemyUI;
    [SerializeField] SpriteRenderer playerStatus, enemyStatus;
    [SerializeField] TextMeshProUGUI playerName, enemyName;

    private void UIInitialization()
    {
        playerUI = GameObject.FindGameObjectsWithTag("PlayerUI");
        enemyUI = GameObject.FindGameObjectsWithTag("EnemyUI");
        HidePlayerUI();
        HideEnemyUI();
    }

    public void UpdatePlayerUI(Pokemon pokemon)
    {
        Debug.Log("Updating player ui");
        foreach (GameObject obj in playerUI) obj.SetActive(true);
        playerName.text = pokemon.Stats.Name;
        if (pokemon.Status != Status.None)
        {
            playerStatus.sprite = StatusSpriteLookup[pokemon.Status.ToString()];
        }
        else
        {
            playerStatus.sprite = null;
        }
    }

    public void UpdateEnemyUI(Pokemon pokemon)
    {
        Debug.Log("Updating Enemy ui");
        foreach (GameObject obj in enemyUI) obj.SetActive(true);
        enemyName.text = pokemon.Stats.Name;
        if (pokemon.Status != Status.None)
        {
            enemyStatus.sprite = StatusSpriteLookup[pokemon.Status.ToString()];
        }
        else
        {
            enemyStatus.sprite = null;
        }
    }

    public void HidePlayerUI() { foreach (GameObject obj in playerUI) obj.SetActive(false); }
    public void HideEnemyUI() { foreach (GameObject obj in enemyUI) obj.SetActive(false); }

    // ---------- Menu Switcher ----------

    [Header("Menu")]
    [SerializeField] private GameObject optionMenu;
    [SerializeField] private GameObject moveMenu;
    [SerializeField] private GameObject backButton;
    [SerializeField] private GameObject pokeMenu;

    static Color faintedColor = new Color(218, 114, 8);
    static Color defaultColor = new Color(204, 205, 224);
    static Color activeColor = new Color(133, 136, 194);

    private Color GetColor(PokeType type)
    {
        Color color = Color.white;
        switch (type)
        {
            case PokeType.Grass:
                ColorUtility.TryParseHtmlString("#01B400", out color);
                return color;
            case PokeType.Fire:
                ColorUtility.TryParseHtmlString("#FF3F3F", out color);
                return color;
            case PokeType.Water:
                ColorUtility.TryParseHtmlString("#4576FF", out color);
                return color;
            case PokeType.Electric:
                ColorUtility.TryParseHtmlString("#FFFB3F", out color);
                return color;
            case PokeType.Bug:
                ColorUtility.TryParseHtmlString("#75BE22", out color);
                return color;
            case PokeType.Flying:
                ColorUtility.TryParseHtmlString("#99C8DA", out color);
                return color;
            case PokeType.Rock:
                ColorUtility.TryParseHtmlString("#EEC078", out color);
                return color;
            case PokeType.Poison:
                ColorUtility.TryParseHtmlString("#A866C4", out color);
                return color;
            case PokeType.Ground:
                ColorUtility.TryParseHtmlString("#B46E00", out color);
                return color;
            case PokeType.Ice:
                ColorUtility.TryParseHtmlString("#49FEFF", out color);
                return color;
            case PokeType.Fighting:
                ColorUtility.TryParseHtmlString("#EE5722", out color);
                return color;
            case PokeType.Psychic:
                ColorUtility.TryParseHtmlString("#DE309A", out color);
                return color;
            case PokeType.Ghost:
                ColorUtility.TryParseHtmlString("#901AA5", out color);
                return color;
            case PokeType.Dragon:
                ColorUtility.TryParseHtmlString("#6534BF", out color);
                return color;
            case PokeType.Dark:           // unintentional 
                ColorUtility.TryParseHtmlString("#676767", out color);
                return color;
            case PokeType.Steel:
                ColorUtility.TryParseHtmlString("#BEBEBE", out color);
                return color;
            case PokeType.Fairy:
                ColorUtility.TryParseHtmlString("#FF62F6", out color);
                return color;
            default:
                color = defaultColor;
                return color;
        }
    }

    public void UpdateMoveButtons()
    {
        Image[] moveButtons = moveMenu.GetComponentsInChildren<Image>();
        TextMeshProUGUI[] moveNames = moveMenu.GetComponentsInChildren<TextMeshProUGUI>();
        for (int i = 0; i < moveButtons.Length; i++)
        {
            Move move = gameController.GetPlayerMove(i);
            if (move is null)
            {
                Debug.Log("Move was null");
                moveButtons[i].gameObject.SetActive(false);
            }
            else
            {
                moveButtons[i].gameObject.SetActive(true);
                moveButtons[i].color = GetColor(move.Data.Type);
                moveNames[i].text = move.Data.Name;
            }
        }
    }

    public void UpdateSwitchButtons()
    {
        Image[] pokeButtons = pokeMenu.GetComponentsInChildren<Image>();
        TextMeshProUGUI[] pokeNames = pokeMenu.GetComponentsInChildren<TextMeshProUGUI>();
        for (int i = 0; i < pokeButtons.Length; i++)
        {
            Pokemon pokemon = gameController.GetPlayerPokemon(i);
            if (pokemon is null)
            {
                pokeButtons[i].gameObject.SetActive(false);
            }
            else
            {
                pokeButtons[i].gameObject.SetActive(true);
                Color color;
                if (pokemon.IsDead)
                {
                    pokeButtons[i].color = faintedColor;
                    ColorUtility.TryParseHtmlString("#DF6F00", out color);
                }
                else if (pokemon == gameController.GetPlayerActive())
                {
                    pokeButtons[i].color = activeColor;
                    ColorUtility.TryParseHtmlString("#7174AD", out color);
                }
                else
                {
                    Debug.Log("Default");
                    ColorUtility.TryParseHtmlString("#CCCDE0", out color);
                }

                pokeButtons[i].color = color;
                pokeNames[i].text = pokemon.Stats.Name;
            }
        }
    }

    public enum Menu
    {
        None,
        OptionMenu,
        MoveMenu,
        PokeMenu
    }
    public void SwitchMenu(Menu menu, bool setBack = true)
    {
        HideButtonTooltip();
        switch (menu)
        {
            case Menu.None:
                optionMenu.SetActive(false);
                moveMenu.SetActive(false);
                pokeMenu.SetActive(false);
                backButton.SetActive(false);
                break;
            case Menu.OptionMenu:
                optionMenu.SetActive(true);
                moveMenu.SetActive(false);
                pokeMenu.SetActive(false);
                backButton.SetActive(false);
                break;
            case Menu.MoveMenu:
                optionMenu.SetActive(false);
                moveMenu.SetActive(true);
                pokeMenu.SetActive(false);
                backButton.SetActive(setBack);
                UpdateMoveButtons();
                break;
            case Menu.PokeMenu:
                optionMenu.SetActive(false);
                moveMenu.SetActive(false);
                pokeMenu.SetActive(true);
                backButton.SetActive(setBack);
                UpdateSwitchButtons();
                break;
        }
    }

    // ---------- animations ----------

    [Header("Animations")]
    [SerializeField] Transform playerSwitch;
    [SerializeField] Transform enemySwitch;
    [SerializeField] GameObject playerPokemon, enemyPokemon, energyBall;
    private Vector2 playerOrigin, enemyOrigin;
    [SerializeField] float SwitchAnimationLength = 0.75f, FlashLength = 0.125f, AttackAnimationLength = 0.5f;
    private bool playerSwitchedOut = true, enemySwitchedOut = true;

    private void AnimationInitialization()
    {
        playerOrigin = playerPokemon.transform.position;
        enemyOrigin = enemyPokemon.transform.position;
    }

    public async Awaitable SwitchOut(bool isEnemy = false)
    {
        if (isEnemy) 
        {
            if (enemySwitchedOut) return;
            HideEnemyTooltip();
            HideEnemyUI();
            StartCoroutine(SwitchAnimator(enemyPokemon, enemyOrigin, enemySwitch.position));
            enemySwitchedOut = true;
        }
        else
        {
            if (playerSwitchedOut) return;
            HidePlayerTooltip();
            HidePlayerUI();
            StartCoroutine(SwitchAnimator(playerPokemon, playerOrigin, playerSwitch.position));
            playerSwitchedOut = true;
        }
        while (!FinishedSwitch)
        {
            await Awaitable.NextFrameAsync();
        }
    }

    public async Awaitable SwitchIn(Pokemon pokemon, bool isEnemy = false)
    {
        if (isEnemy)
        {
            if (!enemySwitchedOut) await SwitchOut(isEnemy);
            enemyPokemon.GetComponent<SpriteRenderer>().sprite = PokemonSpriteLookup[pokemon.Stats.Name + Idle];
            StartCoroutine(SwitchAnimator(enemyPokemon, enemySwitch.position, enemyOrigin));
            enemySwitchedOut = false;
        }
        else
        {
            if (!playerSwitchedOut) await SwitchOut(isEnemy);
            playerPokemon.GetComponent<SpriteRenderer>().sprite = PokemonSpriteLookup[pokemon.Stats.Name + Idle];
            StartCoroutine(SwitchAnimator(playerPokemon, playerSwitch.position, playerOrigin));
            playerSwitchedOut = false;
        }
        while (!FinishedSwitch)
        {
            await Awaitable.NextFrameAsync();
        }
        if (isEnemy)
        {
            UpdateEnemyTooltip(pokemon);
            UpdateEnemyUI(pokemon);
        }
        else
        {
            UpdatePlayerTooltip(pokemon);
            UpdatePlayerUI(pokemon);
        }
    }

    public bool FinishedSwitch { get; private set; }
    private IEnumerator SwitchAnimator(GameObject pokemon, Vector2 start, Vector2 end)
    {
        FinishedSwitch = false;
        float elapsed = 0f;
        while (elapsed < SwitchAnimationLength)
        {
            elapsed += Time.deltaTime;
            float f = elapsed / SwitchAnimationLength;
            pokemon.transform.position = Vector2.Lerp(start, end, f);
            yield return null;
        }
        FinishedSwitch = true;
        yield break;
    }

    public async Awaitable AttackAnimation(bool performedByEnemy = false)
    {
        if (performedByEnemy)
        {
            StartCoroutine(AttackAnimator(enemyPokemon, performedByEnemy, enemyOrigin, playerOrigin));
        }
        else
        {
            StartCoroutine(AttackAnimator(playerPokemon, performedByEnemy, playerOrigin, enemyOrigin));
        }
        while (!FinishedAttack)
        {
            await Awaitable.NextFrameAsync();
        }
    }

    // messy but it works
    public bool FinishedAttack {  get; private set; }
    private IEnumerator AttackAnimator(GameObject pokemon, bool performedByEnemy, Vector2 start, Vector2 end)
    {
        FinishedAttack = false;
        SpriteRenderer pokemonSprite = pokemon.GetComponent<SpriteRenderer>();
        string name = (performedByEnemy ? gameController.GetEnemyActive().Stats.Name : gameController.GetPlayerActive().Stats.Name);
        pokemonSprite.sprite = PokemonSpriteLookup[name + Attack];

        float elapsed = 0f;
        
        energyBall.SetActive(true);
        while (elapsed < AttackAnimationLength)
        {
            elapsed += Time.deltaTime;
            float f = elapsed / (AttackAnimationLength);
            energyBall.transform.position = Vector2.Lerp(start, end, f);
            yield return null;
        }
        energyBall.SetActive(false);
        pokemonSprite.sprite = PokemonSpriteLookup[name + Idle];

        if (performedByEnemy)
        {
            PlayerBar.SetHealthAnimated(gameController.GetPlayerActive().GetPercentHP());
        }
        else
        {
            EnemyBar.SetHealthAnimated(gameController.GetEnemyActive().GetPercentHP());
        }
        audioSource.PlayOneShot(hitSound, 3f);
        StartCoroutine(FlashAnimator(performedByEnemy));
        
        yield return new WaitForSecondsRealtime(AttackAnimationLength);

        FinishedAttack = true;
        yield break;
    }

    private IEnumerator FlashAnimator(bool performedByEnemy)
    {
        SpriteRenderer pokemonSprite;
        string name;
        if (performedByEnemy)
        {
            name = gameController.GetPlayerActive().Stats.Name;
            pokemonSprite = playerPokemon.GetComponent<SpriteRenderer>();
        }
        else
        {
            name = gameController.GetEnemyActive().Stats.Name;
            pokemonSprite = enemyPokemon.GetComponent<SpriteRenderer>();
        }
        for (int i = 0; i < 4; i++)
        {
            if (i % 2 == 0)
            {
                pokemonSprite.sprite = PokemonSpriteLookup[name + TakeDamage];
            }
            else
            {
                pokemonSprite.sprite = PokemonSpriteLookup[name + Idle];
            }
            yield return new WaitForSecondsRealtime(FlashLength);
        }
        yield break;
    }

    // ---------- Tooltips ----------
    [Header("Tooltips")]
    [SerializeField] Tooltip playerTooltip;
    [SerializeField] Tooltip enemyTooltip;
    [SerializeField] Tooltip buttonTooltip;

    public void UpdatePlayerTooltip(Pokemon pokemon)
    {
        playerTooltip.gameObject.SetActive(true);
        playerTooltip.UpdateTooltip(pokemon);
    }
    public void UpdateEnemyTooltip(Pokemon pokemon)
    {
        enemyTooltip.gameObject.SetActive(true);
        enemyTooltip.UpdateTooltip(pokemon);
    }

    public void UpdateButtonTooltip(Pokemon pokemon)
    {
        buttonTooltip.gameObject.SetActive(true);
        buttonTooltip.UpdateTooltip(pokemon);
    }
    public void UpdateButtonTooltip(Move move)
    {
        buttonTooltip.gameObject.SetActive(true);
        buttonTooltip.UpdateTooltip(move);
    }

    public void HidePlayerTooltip() { playerTooltip.gameObject.SetActive(false); }
    public void HideEnemyTooltip() { enemyTooltip.gameObject.SetActive(false); }
    public void HideButtonTooltip() { buttonTooltip.gameObject.SetActive(false); }


    // ---------- Text Printer ----------

    [Header("Text Printer")]
    [SerializeField] private TextMeshProUGUI textbox;
    [Range(0f, 0.1f)]
    [SerializeField] private float textSpeed;

    private Coroutine activePrinter;
    private string currentText;
    public bool FinishedPrinting { get; private set; }

    public void PrintText(string text)
    {
        text = text.Trim();
        currentText = text;
        if (activePrinter != null) StopCoroutine(activePrinter);
        activePrinter = StartCoroutine(Printer(text));
    }

    public async Awaitable PrintTextAsync(string text, int delay = 1000)
    {
        PrintText(text);
        while (!FinishedPrinting) await Awaitable.NextFrameAsync();
        if (delay > 0) await Task.Delay(delay);
        Debug.Log(text);
    }

    public void CancelPrint()
    {
        if (activePrinter != null) StopCoroutine(activePrinter);
        textbox.text = currentText;
        FinishedPrinting = true;
    }

    private IEnumerator Printer(string text)
    {
        FinishedPrinting = false;
        textbox.text = string.Empty;
        
        for (int i = 0; i < text.Length; i++)
        {
            textbox.text += text[i];
            yield return new WaitForSecondsRealtime(textSpeed);
        }

        textbox.text = currentText;
        activePrinter = null; // end 
        FinishedPrinting = true;
        yield break;
    }

}