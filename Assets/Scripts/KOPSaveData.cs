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
    const string Key = "KOP_13_SAVE_";
    public static KOPSaveData Data { get; private set; }

    public static void Load()
    {
        if (Data != null) return;
        Data = new KOPSaveData();
        Data.schemaVersion = PlayerPrefs.GetInt(Key + "schemaVersion", Data.schemaVersion);
        Data.coins = PlayerPrefs.GetInt(Key + "coins", Data.coins);
        Data.careerLevel = PlayerPrefs.GetInt(Key + "careerLevel", Data.careerLevel);
        Data.careerXP = PlayerPrefs.GetInt(Key + "careerXP", Data.careerXP);
        Data.totalShots = PlayerPrefs.GetInt(Key + "totalShots", Data.totalShots);
        Data.totalGoals = PlayerPrefs.GetInt(Key + "totalGoals", Data.totalGoals);
        Data.streak = PlayerPrefs.GetInt(Key + "streak", Data.streak);
        Data.bestStreak = PlayerPrefs.GetInt(Key + "bestStreak", Data.bestStreak);
        Data.selectedKit = PlayerPrefs.GetInt(Key + "selectedKit", Data.selectedKit);
        Data.selectedStadium = PlayerPrefs.GetInt(Key + "selectedStadium", Data.selectedStadium);
        Data.shotPowerLevel = PlayerPrefs.GetInt(Key + "shotPowerLevel", Data.shotPowerLevel);
        Data.shotAccuracyLevel = PlayerPrefs.GetInt(Key + "shotAccuracyLevel", Data.shotAccuracyLevel);
        Data.composureLevel = PlayerPrefs.GetInt(Key + "composureLevel", Data.composureLevel);
        Data.careerMatches = PlayerPrefs.GetInt(Key + "careerMatches", Data.careerMatches);
        Data.completedMatches = PlayerPrefs.GetInt(Key + "completedMatches", Data.completedMatches);
        Data.cupWins = PlayerPrefs.GetInt(Key + "cupWins", Data.cupWins);
        Data.trainingShots = PlayerPrefs.GetInt(Key + "trainingShots", Data.trainingShots);
        Data.goalkeeperDifficulty = PlayerPrefs.GetInt(Key + "goalkeeperDifficulty", Data.goalkeeperDifficulty);
        Data.selectedTeam = PlayerPrefs.GetInt(Key + "selectedTeam", Data.selectedTeam);
        Data.cleanGoals = PlayerPrefs.GetInt(Key + "cleanGoals", Data.cleanGoals);
        Data.musicVolume = PlayerPrefs.GetFloat(Key + "musicVolume", Data.musicVolume);
        Data.sfxVolume = PlayerPrefs.GetFloat(Key + "sfxVolume", Data.sfxVolume);
        Data.vibration = PlayerPrefs.GetInt(Key + "vibration", Data.vibration ? 1 : 0) != 0;
        Data.playerName = PlayerPrefs.GetString(Key + "playerName", Data.playerName);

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
        PlayerPrefs.SetInt(Key + "schemaVersion", Data.schemaVersion);
        PlayerPrefs.SetInt(Key + "coins", Data.coins);
        PlayerPrefs.SetInt(Key + "careerLevel", Data.careerLevel);
        PlayerPrefs.SetInt(Key + "careerXP", Data.careerXP);
        PlayerPrefs.SetInt(Key + "totalShots", Data.totalShots);
        PlayerPrefs.SetInt(Key + "totalGoals", Data.totalGoals);
        PlayerPrefs.SetInt(Key + "streak", Data.streak);
        PlayerPrefs.SetInt(Key + "bestStreak", Data.bestStreak);
        PlayerPrefs.SetInt(Key + "selectedKit", Data.selectedKit);
        PlayerPrefs.SetInt(Key + "selectedStadium", Data.selectedStadium);
        PlayerPrefs.SetInt(Key + "shotPowerLevel", Data.shotPowerLevel);
        PlayerPrefs.SetInt(Key + "shotAccuracyLevel", Data.shotAccuracyLevel);
        PlayerPrefs.SetInt(Key + "composureLevel", Data.composureLevel);
        PlayerPrefs.SetInt(Key + "careerMatches", Data.careerMatches);
        PlayerPrefs.SetInt(Key + "completedMatches", Data.completedMatches);
        PlayerPrefs.SetInt(Key + "cupWins", Data.cupWins);
        PlayerPrefs.SetInt(Key + "trainingShots", Data.trainingShots);
        PlayerPrefs.SetInt(Key + "goalkeeperDifficulty", Data.goalkeeperDifficulty);
        PlayerPrefs.SetInt(Key + "selectedTeam", Data.selectedTeam);
        PlayerPrefs.SetInt(Key + "cleanGoals", Data.cleanGoals);
        PlayerPrefs.SetFloat(Key + "musicVolume", Data.musicVolume);
        PlayerPrefs.SetFloat(Key + "sfxVolume", Data.sfxVolume);
        PlayerPrefs.SetInt(Key + "vibration", Data.vibration ? 1 : 0);
        PlayerPrefs.SetString(Key + "playerName", Data.playerName ?? "PLAYER");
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
        if (skill != "power" && skill != "accuracy" && skill != "composure") return false;
        Data.coins -= cost;
        if (skill == "power") Data.shotPowerLevel++;
        else if (skill == "accuracy") Data.shotAccuracyLevel++;
        else if (skill == "composure") Data.composureLevel++;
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
