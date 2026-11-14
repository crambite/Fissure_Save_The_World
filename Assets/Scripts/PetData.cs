/*
    Daven Lim
    14/11/2026
    PetData class responsible for storing the pet's information, level progression, and bond data for saving and loading.
*/

public class PetData
{
    public string petName;

    public string description;

    public int currentLevel;

    public int currentExp;

    public int currentMultiplierExpPercentage;

    public int bondMeterPercentage;

    /// <summary>
    /// Initializes a new PetData instance with the pet's information, level progression, and bond data.
    /// </summary>
    /// <param name="name"> Name of the pet </param>
    /// <param name="description"> Description of the pet </param>
    /// <param name="currentLevel"> Current level of the pet </param>
    /// <param name="currentExp"> Current experience points of the pet </param>
    /// <param name="currentMultiplierExpPercentage"> Current EXP multiplier percentage of the pet </param>
    /// <param name="bondMeterPercentage"> Current bond percentage of the pet </param>
    public PetData(string name, string description, int currentLevel, int currentExp, int currentMultiplierExpPercentage, int bondMeterPercentage)
    {
        this.petName = name;
        this.description = description;
        this.currentLevel = currentLevel;
        this.currentExp = currentExp;
        this.currentMultiplierExpPercentage = currentMultiplierExpPercentage;
        this.bondMeterPercentage = bondMeterPercentage;
    }
}
