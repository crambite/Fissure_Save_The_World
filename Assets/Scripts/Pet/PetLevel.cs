/*
    Daven Lim
    14/11/2026
    PetLevel class responsible for managing the pet's experience points, level progression, and leveling requirement.
*/

public class PetLevel
{
    public int nextLevelExp;

    // Savable data
    public int currentExp;

    // Savable data
    public int currentLevel;

    public int maxLevel = 40;

    // Savable data
    public int currentExpMultiplierPercentage;

    int maxExpMultiplierPercentage = 200;

    int baseExpRequired = 200;

    int expIncreasePerLevel = 20;

    public PetLevel()
    {
        currentExp = 0;
        currentLevel = 1;
        CalculateNextLevelExp();
        currentExpMultiplierPercentage = 100;
    }

    public void LoadConfigData(PetConfig petConfig)
    {
        baseExpRequired = petConfig.baseExpRequired;
        expIncreasePerLevel = petConfig.expIncreasePerLevel;
        maxLevel = petConfig.maxLevel;
        maxExpMultiplierPercentage = petConfig.maxExpMultiplierPercentage;

        currentExpMultiplierPercentage = System.Math.Min(currentExpMultiplierPercentage, maxExpMultiplierPercentage);
        CalculateNextLevelExp();
    }

    /// <summary>
    /// Adds Exp to the currentExp of the pet
    /// </summary>
    /// <param name="Exp"> Amount of xp added to the pet </param>
    public void AddExp(int Exp)
    {
        currentExp += Exp * currentExpMultiplierPercentage / 100;

        LevelUp();
    }

    /// <summary>
    /// Increase the Exp multiplayer of the pet
    /// </summary>
    /// <param name="increasePercentage"> Percentage increase of Exp multiplier </param>
    public void IncreaseExpMultiplier(int increasePercentage)
    {
        currentExpMultiplierPercentage = System.Math.Min(currentExpMultiplierPercentage + increasePercentage, maxExpMultiplierPercentage);
    }

    /// <summary>
    /// Levels up the pet and transfers remaning XP for the next level
    /// </summary>
    void LevelUp()
    {
        // Ensure that pet cannot level past the max level
        if (currentLevel >= maxLevel)
        {
            currentLevel = maxLevel;
            return;
        }

        while (currentExp >= nextLevelExp)
        {
            currentExp -= nextLevelExp;

            currentLevel++;

            CalculateNextLevelExp();
        }
    }

    /// <summary>
    /// Calculates the required xp for the next level
    /// </summary>
    public void CalculateNextLevelExp()
    {
        nextLevelExp = baseExpRequired + expIncreasePerLevel * (currentLevel - 1);
    }
}
