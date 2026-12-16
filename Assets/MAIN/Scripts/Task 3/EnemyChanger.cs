using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyChanger : MonoBehaviour
{
    public Enemy enemyPrefab;
    public Transform spawnRoot;
    public TMP_InputField nameInput;
    public TMP_InputField healthInput;
    public TMP_InputField levelInput;

    public Button btnHealthFilter;
    public Button btnLevelFilter;
    public Button btnReset;
    public Button btnBoss;

    private Enemy[] enemies;

    void Start()
    {
        enemies = new Enemy[10];
        for (int i = 0; i < enemies.Length; i++)
        {
            Vector3 localPos = new Vector3(i * 6f, 0, Random.Range(-1f, 1f));
            Vector3 worldPos = spawnRoot.TransformPoint(localPos);
            enemies[i] = Instantiate(enemyPrefab, worldPos, spawnRoot.rotation, spawnRoot);
            enemies[i].Init("Enemy" + i, Random.Range(10, 100), Random.Range(1, 5));
        }

        btnHealthFilter.onClick.AddListener(FilterByHealth);
        btnLevelFilter.onClick.AddListener(FilterByLevel);
        btnReset.onClick.AddListener(ResetAll);
        btnBoss.onClick.AddListener(MakeBoss);
    }

    public void FilterByHealth()
    {
        if (!int.TryParse(healthInput.text, out int n)) return;
        foreach (var e in enemies)
            e.SetActiveState(e.health > n);
    }

    public void FilterByLevel()
    {
        if (!int.TryParse(levelInput.text, out int lvl)) return;
        foreach (var e in enemies)
            e.SetActiveState(e.level == lvl);
    }

    public void ResetAll()
    {
        foreach (var e in enemies)
            e.SetActiveState(true);
    }

    public void MakeBoss()
    {
        string targetName = nameInput.text;
        foreach (var e in enemies)
        {
            if (e.enemyName == targetName)
            {
                e.enemyName = "Boss";
                e.level += 1;
                e.health *= 3;
                e.UpdateUI();
            }
        }
    }
}