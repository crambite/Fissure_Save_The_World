# Fissure_Save_The_World
DDA and ITD y2s2 project

## Current Features
The pet management system tracks pet ownership, progression, bonding, and the currently selected pet. Player and pet state is organized into `PlayerData` and `PetData` objects for in-memory saving and loading; external persistence is not connected yet.

Player Setup: `PlayerManager` creates the default player `crambite` with Doggo at level 1, 0 EXP, a 100% EXP multiplier, and 0 bond. On startup, it loads the player's pet data into the inventory and selects Doggo.

Inventory: `InventoryManager` tracks available pets and owned pets, loads pet progression from `PetData`, and raises `SwapCurrentPet` when the selected pet changes. Bond and rift managers follow that event to act on the selected pet.

Pet Management: `PetManager` manages each pet's name, level, EXP, EXP multiplier, and bond progression. It updates its `PetData` snapshot when saving and applies supplied data when loading.

Pet Leveling System: Allows pets to gain EXP, level up, and carry over remaining EXP to the next level. Pets start at level 1 with a 100% EXP multiplier. The current testing requirement is 200 EXP per level, with a maximum level of 40. The formula for future level requirements is still a placeholder.

EXP Multiplier: Increases the amount of EXP earned based on the pet's bond progression.

Pet Bonding System: Tracks the bond percentage between the player and each pet, increasing the EXP multiplier when bond increases. Playing adds 5 bond percentage points and petting adds 2. `BondManager` applies these interactions to the currently selected pet.

Player Data Saving: `PlayerManager.SaveData()` collects the current data for owned pets into a `PlayerData` object and logs the username and each pet's stats. `LoadData()` restores that data into the inventory. Data currently remains in memory; database or file persistence is not implemented.

Rift Management: Adds a base RiftManager class that shows a rift on startup, hides it on completion, and awards EXP to the current pet. 
Includes win/loss outcomes and cooldown fields for future integration. A testing method logs the pet's EXP and level and respawns the rift after 5 seconds.

UI Navigation: `UIManager` switches between the home, rift, and bond screens and provides save and pet acquisition button actions.

## Unity Inspector References
- `PlayerManager`: assign the `inventoryManager` GameObject, which must have an `InventoryManager` component.
- `InventoryManager`: populate `petList` with the pet GameObjects. Each must have a `PetManager` component, and its pet name must match the name used in `PetData`.
- `RiftManager`: assign the rift GameObject and the `InventoryManager` component.
- `UIManager`: assign the player GameObject (with `PlayerManager`) and the home, rift, and bond UI GameObjects.
- `BondManager`: assign the `InventoryManager` component so it can follow current pet changes.

Code Documentation: Script headers and XML comments describe key data, inventory, bonding, rift, and UI behaviours.
