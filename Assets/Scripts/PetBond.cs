/*
    Daven Lim
    14/11/2026
    PetBond class responsible for managing the pet's bond progression and triggering events when its bond increases.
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

    public PetBond()
    {
        currentBondMeterPercentage = 0;
    }

    public void IncreaseBond(int bondIncreasePercentage)
    {
        // Prevent bond meter from going over max
        if (currentBondMeterPercentage >= maxBondMeterPercentage)
        {
            return;
        }

        currentBondMeterPercentage += bondIncreasePercentage;

        // Trigger event
        OnBondIncrease?.Invoke(bondIncreasePercentage);
    }

    public void Play()
    {
        
    }

    public void Pet()
    {
        
    }
}
