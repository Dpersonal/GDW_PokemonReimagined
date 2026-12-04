using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{

    public static bool WonBattle;
    [SerializeField] GameObject win, lose;
    [SerializeField] TextMeshProUGUI text;

    void Start()
    {
        if (WonBattle)
        {
            win.SetActive(true);
            text.text = "You Win!";
        }
        else
        {
            lose.SetActive(true);
            text.text = "You Lose...";
        }
    }

    public void LoadMain()
    {
        SceneManager.LoadScene("MainMenu");
    }

}
