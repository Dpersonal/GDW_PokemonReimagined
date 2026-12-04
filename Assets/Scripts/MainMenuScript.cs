using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenuScript : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI title;

    private void Start()
    {
        if (Random.value > 0.9f)
        {
            title.text = "POKEMON (No specific one) but we added Quick Time Events to reduce RNG";
        }
    }

    public void LoadGame()
    {
        //replace with better code
        SceneManager.LoadScene("BattleScene");
    }
    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }
}
