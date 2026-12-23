
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int level = 1;
    public int experience;
    public int experienceToNextLevel = 100;

    void Start()
    {
        if (GameManager.Instance != null)
            experience = GameManager.Instance.XP;

        UpdateLevel();
    }

    public void AddExperience(int amount)
    {
        experience += Mathf.Max(0, amount);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.XP = experience;
            GameManager.Instance.Save();
        }

        UpdateLevel();
    }

    void UpdateLevel()
    {
        while (experience >= experienceToNextLevel)
        {
            experience -= experienceToNextLevel;
            level++;
            experienceToNextLevel += 50;

            Debug.Log("LEVEL UP! Level: " + level);
        }
    }
}
