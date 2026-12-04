using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tooltip : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI NameText, StatsText, DescriptionText;
    [SerializeField] Image StatusSprite, Type1Sprite, Type2Sprite;

    public void UpdateTooltip(Pokemon pokemon)
    {
        NameText.text = pokemon.Stats.Name;

        if (pokemon.IsDead)
        {
            StatusSprite.sprite = UIManager.StatusSpriteLookup["Fainted"];
        }
        else
        {
            switch (pokemon.Status)
            {
                case Status.Poisoned:
                case Status.BadlyPoisoned:
                    StatusSprite.sprite = UIManager.StatusSpriteLookup[Status.Poisoned.ToString()];
                    break;
                case Status.None:
                    StatusSprite.sprite = null;
                    break;
                default:
                    StatusSprite.sprite = UIManager.StatusSpriteLookup[pokemon.Status.ToString()];
                    break;
            }
        }

        Type1Sprite.sprite = UIManager.TypeSpriteLookup[pokemon.Stats.Type1 + "Type"];

        if (pokemon.Stats.Type2 != PokeType.None)
            Type2Sprite.sprite = UIManager.TypeSpriteLookup[pokemon.Stats.Type2 + "Type"];
        else
            Type2Sprite.sprite = null;

        StatsText.text = $"HP: {pokemon.HP}/{pokemon.Stats.MaxHP}";

        DescriptionText.text = pokemon.Stats.Description;
    }

    public void UpdateTooltip(Move move)
    {
        NameText.text = move.Data.Name;

        StatusSprite.sprite = null;

        Type1Sprite.sprite = UIManager.TypeSpriteLookup[move.Data.Type + "Type"];

        Type2Sprite.sprite = null;

        StatsText.text = $"Pow: {move.Data.Power}    Acc: {move.Data.Accuracy}";

        DescriptionText.text = move.Data.Description;
    }
}
