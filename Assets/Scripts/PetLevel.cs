/*
    Daven Lim
    14/11/2026
    PetLevel class responsible for managing the pet's experience points, level progression, and leveling requirement.
*/

public class PetLevel
{
    public int nextLevelExp {get; private set;}

    // Savable data
    public int currentExp;

    // Savable data
    public int currentLevel;

    int maxLevel = 40;

    // Savable data
    public int currentExpMultiplierPercentage;

    int maxExpMultiplierPercentage = 200;

    public PetLevel()
    {
        currentExp = 0;
        currentLevel = 1;
        nextLevelExp = 200; // Testing value
        currentExpMultiplierPercentage = 100;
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
        // Prevent multiplierExpPercentage from exceeding the max amount
        if (currentExpMultiplierPercentage >= maxExpMultiplierPercentage)
        {
            currentExpMultiplierPercentage = maxExpMultiplierPercentage;

            return;
        }

        currentExpMultiplierPercentage += increasePercentage;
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

        if (currentExp >= nextLevelExp)
        {
            currentExp -= nextLevelExp;

            currentLevel++;

            CalculateNextLevelExp();
        }
    }

    /// <summary>
    /// Calculates the required xp for the next level
    /// </summary>
    void CalculateNextLevelExp()
    {
        // Formula to calculate Exp here
    }
}
