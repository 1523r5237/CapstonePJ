using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterInfoUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI attackText;
    public TextMeshProUGUI speedText;

    public void UpdateCharacterInfo(Character character)
    {
        nameText.text = character.name;
        healthSlider.maxValue = character.maxHealth;
        healthSlider.value = character.currentHealth;
        healthText.text = $"{character.currentHealth} / {character.maxHealth}";
        attackText.text = $"{character.attack}";
        speedText.text = $"{character.speed}";
    }
}
