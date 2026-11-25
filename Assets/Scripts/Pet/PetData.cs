/*
    Daven Lim
    14/11/2026
    PetData class responsible for storing the pet's information, level progression, and bond data for saving and loading.
*/

[System.Serializable]
public class PetData
{
    public string petName;

    public int currentLevel;

    public int currentExp;

    public int currentExpMultiplierPercentage;

    public int bondMeterPercentage;

    /// <summary>
    /// Initializes a new PetData instance with the pet's information, level progression, and bond data
    /// </summary>
    /// <param name="petName"> Name of the pet </param>
    /// <param name="currentLevel"> Current level of the pet </param>
    /// <param name="currentExp"> Current experience points of the pet </param>
    /// <param name="currentExpMultiplierPercentage"> Current EXP multiplier percentage of the pet </param>
    /// <param name="bondMeterPercentage"> Current bond percentage of the pet </param>
    public PetData(string petName, int currentLevel, int currentExp, int currentExpMultiplierPercentage, int bondMeterPercentage)
    {
        this.petName = petName;
        this.currentLevel = currentLevel;
        this.currentExp = currentExp;
        this.currentExpMultiplierPercentage = currentExpMultiplierPercentage;
        this.bondMeterPercentage = bondMeterPercentage;
    }
}
