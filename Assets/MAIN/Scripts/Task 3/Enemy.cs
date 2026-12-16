using UnityEngine;
using TMPro;

public class Enemy : MonoBehaviour
{
    public string enemyName;
    public int health;
    public int level;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI levelText;

    public void Init(string name, int hp, int lvl)
    {
        enemyName = name;
        health = hp;
        level = lvl;
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (nameText != null) nameText.text = enemyName;
        if (healthText != null) healthText.text = "HP: " + health;
        if (levelText != null) levelText.text = "Lvl: " + level;
    }

    public void SetActiveState(bool active)
    {
        gameObject.SetActive(active);
    }
}