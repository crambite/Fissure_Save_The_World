/*
    Daven Lim
    8/12/2026
    GameConfig script storing the config details for pet, bond and rift
*/

using UnityEngine;

public class GameConfig : MonoBehaviour
{
    public static BondConfig Bond;
    public static PetConfig Pet;
    public static RiftConfig Rift;
}

public class BondConfig
{
    public int feedBondIncrease;
    public int foodToIncreaseBond;
    public int playBondIncrease;

    public BondConfig() : this(2, 3, 5)
    {
    }

    public BondConfig(int feedBondIncrease, int foodToIncreaseBond, int playBondIncrease)
    {
        this.feedBondIncrease = feedBondIncrease;
        this.foodToIncreaseBond = foodToIncreaseBond;
        this.playBondIncrease = playBondIncrease;
    }
}

public class PetConfig
{
    public int baseExpRequired;
    public int expIncreasePerLevel;
    public int maxExpMultiplierPercentage;
    public int maxLevel;

    public PetConfig() : this(200, 20, 200, 40)
    {
    }

    public PetConfig(int baseExpRequired, int expIncreasePerLevel, int maxExpMultiplierPercentage, int maxLevel)
    {
        this.baseExpRequired = baseExpRequired;
        this.expIncreasePerLevel = expIncreasePerLevel;
        this.maxExpMultiplierPercentage = maxExpMultiplierPercentage;
        this.maxLevel = maxLevel;
    }
}

public class RiftConfig
{
    public int expDropped;
    public int gengarChance;
    public int riftCooldown;
    public int verityChance;

    public RiftConfig() : this(100, 10, 10, 10)
    {
    }

    public RiftConfig(int expDropped, int gengarChance, int riftCooldown, int verityChance)
    {
        this.expDropped = expDropped;
        this.gengarChance = gengarChance;
        this.riftCooldown = riftCooldown;
        this.verityChance = verityChance;
    }
}
