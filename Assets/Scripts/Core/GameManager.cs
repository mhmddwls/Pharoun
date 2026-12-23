
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int Artifacts;
    public int XP;
    public int Health = 100;

    private const string SaveVersion = "save_version";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void Collect()
    {
        Artifacts++;
        XP += 25;
        Save();
    }

    public void Save()
    {
        PlayerPrefs.SetInt("artifacts", Artifacts);
        PlayerPrefs.SetInt("xp", XP);
        PlayerPrefs.SetInt("health", Health);
        PlayerPrefs.SetInt(SaveVersion, 1);

        if (QuestManager.Instance != null)
            QuestManager.Instance.SaveQuests();

        PlayerPrefs.Save();
    }

    public void Load()
    {
        Artifacts = PlayerPrefs.GetInt("artifacts", 0);
        XP = PlayerPrefs.GetInt("xp", 0);
        Health = PlayerPrefs.GetInt("health", 100);
    }

    public void ResetSave()
    {
        PlayerPrefs.DeleteAll();

        Artifacts = 0;
        XP = 0;
        Health = 100;

        if (QuestManager.Instance != null)
            QuestManager.Instance.ResetQuests();

        Save();
    }
}
