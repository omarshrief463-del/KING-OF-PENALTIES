using System;
using UnityEngine;

[Serializable]
public class KOPSaveData
{
    public int schemaVersion = 1;
    public int coins = 250;
    public int careerLevel = 1;
    public int careerXP = 0;
    public int totalShots = 0;
    public int totalGoals = 0;
    public int streak = 0;
    public int bestStreak = 0;
    public int selectedKit = 0;
    public int selectedStadium = 0;
    public int shotPowerLevel = 1;
    public int shotAccuracyLevel = 1;
    public int composureLevel = 1;
    public int careerMatches = 0;
    public int completedMatches = 0;
    public int cupWins = 0;
    public int trainingShots = 0;
    public int goalkeeperDifficulty = 1;
    public int selectedTeam = 0;
    public int cleanGoals = 0;
    public float musicVolume = 0.7f;
    public float sfxVolume = 0.85f;
    public bool vibration = true;
    public string playerName = "PLAYER";
}

public static class KOPSave
{
    const string Key = "KOP_13_SAVE";
    public static KOPSaveData Data { get; private set; }

    public static void Load()
    {
        if (Data != null) return;
        string json = PlayerPrefs.GetString(Key, "");
        Data = string.IsNullOrEmpty(json) ? new KOPSaveData() : JsonUtility.FromJson<KOPSaveData>(json);
        if (Data == null) Data = new KOPSaveData();
        Data.coins = Mathf.Max(0, Data.coins);
        Data.careerLevel = Mathf.Max(1, Data.careerLevel);
        Data.careerXP = Mathf.Max(0, Data.careerXP);
        Data.totalShots = Mathf.Max(0, Data.totalShots);
        Data.totalGoals = Mathf.Clamp(Data.totalGoals, 0, Data.totalShots);
        Data.selectedTeam = Mathf.Clamp(Data.selectedTeam, 0, 5);
        Data.selectedKit = Mathf.Clamp(Data.selectedKit, 0, 1);
        Data.goalkeeperDifficulty = Mathf.Clamp(Data.goalkeeperDifficulty, 0, 2);
        Data.shotPowerLevel = Mathf.Clamp(Data.shotPowerLevel, 1, 10);
        Data.shotAccuracyLevel = Mathf.Clamp(Data.shotAccuracyLevel, 1, 10);
        Data.composureLevel = Mathf.Clamp(Data.composureLevel, 1, 10);
    }

    public static void Store()
    {
        if (Data == null) Data = new KOPSaveData();
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }

    public static int XPForNextLevel() { return 100 + (Data.careerLevel - 1) * 35; }

    public static void SetDifficulty(int value)
    {
        Load();
        Data.goalkeeperDifficulty = Mathf.Clamp(value, 0, 2);
        Store();
    }

    public static int UpgradeCost(int currentLevel)
    {
        return 100 + Mathf.Max(0, currentLevel - 1) * 85;
    }

    public static bool UpgradeSkill(string skill)
    {
        Load();
        int level = skill == "power" ? Data.shotPowerLevel :
                    skill == "accuracy" ? Data.shotAccuracyLevel :
                    skill == "composure" ? Data.composureLevel : 99;
        if (level >= 10) return false;
        int cost = UpgradeCost(level);
        if (Data.coins < cost) return false;
        Data.coins -= cost;
        if (skill == "power") Data.shotPowerLevel++;
        else if (skill == "accuracy") Data.shotAccuracyLevel++;
        else if (skill == "composure") Data.composureLevel++;
        else return false;
        Store();
        return true;
    }

    public static void AddXP(int amount)
    {
        Load();
        Data.careerXP += Mathf.Max(0, amount);
        while (Data.careerXP >= XPForNextLevel())
        {
            Data.careerXP -= XPForNextLevel();
            Data.careerLevel++;
            Data.coins += 75;
        }
        Store();
    }

    public static void AddMatchCompleted(bool cupWin)
    {
        Load();
        Data.completedMatches++;
        if (cupWin) Data.cupWins++;
        AddXP(40);
        Store();
    }

    public static void AddTrainingShot()
    {
        Load();
        Data.trainingShots++;
        Store();
    }

    public static void AddShot(bool goal)
    {
        Load();
        Data.totalShots++;
        if (goal) { Data.totalGoals++; Data.cleanGoals++; Data.coins += 15; Data.streak++; Data.bestStreak = Mathf.Max(Data.bestStreak, Data.streak); AddXP(25); }
        else { Data.streak = 0; AddXP(8); }
        Store();
    }
}
