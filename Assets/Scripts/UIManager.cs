using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
// WIP WIP WIP
public class UIManager : MonoBehaviour
{
    public static Dictionary<string, Sprite> SpriteLookup {  get; private set; }

    private void Awake()
    {
        Sprite[] pokeSprites = Resources.LoadAll<Sprite>("PokemonSprites");

        SpriteLookup = new Dictionary<string, Sprite>();

        foreach (Sprite sprite in pokeSprites)
        {
            SpriteLookup.Add(sprite.name, sprite);
            Debug.Log(sprite.name);
        }

        optionMenu = GameObject.FindGameObjectWithTag("OptionMenu");
        moveMenu = GameObject.FindGameObjectWithTag("MoveMenu");
        backButton = GameObject.FindGameObjectWithTag("BackButton");
        
        Debug.Log($"{optionMenu.name}, {moveMenu.name}");
    }


    public HealthBar PlayerBar;
    public HealthBar EnemyBar;

    private GameObject optionMenu;
    private GameObject moveMenu;
    private GameObject backButton;

    // Menu Switcher
    public enum Menu
    {
        None,
        OptionMenu,
        MoveMenu,
    }
    public void SwitchMenu(Menu menu, bool setBack = true)
    {
        switch (menu)
        {
            case Menu.None:
                optionMenu.SetActive(false);
                moveMenu.SetActive(false);
                backButton.SetActive(false);
                break;
            case Menu.OptionMenu:
                optionMenu.SetActive(true);
                moveMenu.SetActive(false);
                backButton.SetActive(false);
                break;
            case Menu.MoveMenu:
                optionMenu.SetActive(false);
                moveMenu.SetActive(true);
                backButton.SetActive(setBack);
                break;
        }
    }

    
    
    // ---------- Text Printer --------------------------------
    private Coroutine activePrinter;
    [SerializeField] private TextMeshProUGUI textbox;
    [Range(0f, 0.1f)]
    [SerializeField] private float textSpeed;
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

    // -------------------------------------------------------
}