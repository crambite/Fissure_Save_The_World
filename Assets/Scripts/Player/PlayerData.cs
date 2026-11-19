/*
    Daven Lim
    16/11/2026
    PlayerData class responsible for storing the player's username and owned pet data for saving and loading.
*/

using System.Collections.Generic;

[System.Serializable]
public class PlayerData
{
    public string username;

    public List<PetData> ownedPetData = new List<PetData>();

    /// <summary>
    /// Initialises
    /// </summary>
    /// <param name="username"> Username of player </param>
    /// <param name="ownedPetData"> Data of owned pets </param>
    public PlayerData(string username, List<PetData> ownedPetData)
    {
        this.username = username;
        this.ownedPetData = ownedPetData;
    }
}
