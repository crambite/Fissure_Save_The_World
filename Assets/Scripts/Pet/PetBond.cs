/*
    Daven Lim
    14/11/2026
    PetBond class responsible for managing the pet's bond progression and triggering events when its bond increases
*/

using System;

public class PetBond
{
    /// <summary>
    /// Triggered when the pet's bond increases
    /// </summary>
    public event Action<int> OnBondIncrease;

    // Savable data
    public int currentBondMeterPercentage;

    int maxBondMeterPercentage = 100;

    public PetAnimationManager petAnimationManager;

    public PetBond()
    {
        currentBondMeterPercentage = 0;
    }

    /// <summary>
    /// Increases the pet's bond and triggers OnBondIncrease
    /// </summary>
    /// <param name="bondIncreasePercentage"> The number of percentage points to add to the bond meter </param>
    public void IncreaseBond(int bondIncreasePercentage)
    {
        // Prevent bond meter from going over max
        if (currentBondMeterPercentage >= maxBondMeterPercentage)
        {
            currentBondMeterPercentage = maxBondMeterPercentage;

            return;
        }

        currentBondMeterPercentage += bondIncreasePercentage;

        // Trigger event
        OnBondIncrease?.Invoke(bondIncreasePercentage);
    }

    /// <summary>
    /// Increases the pet's bond by X percentage points through play
    /// </summary>
    /// <param name="bondIncrease">The number of percentage points to add to the pet's bond</param>
    public void Play(int bondIncrease)
    {
        IncreaseBond(bondIncrease);

        petAnimationManager.SetPetState(PetState.play);
    }

    /// <summary>
    /// Increases the pet's bond by X percentage points through petting
    /// </summary>
    /// <param name="bondIncrease">The number of percentage points to add to the pet's bond</param>
    public void Feed(int bondIncrease)
    {
        IncreaseBond(bondIncrease);

        petAnimationManager.SetPetState(PetState.feed);
    }
}
