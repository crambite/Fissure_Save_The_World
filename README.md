# Fissure_Save_The_World
DDA and ITD y2s2 project

## Current Features
The pet management system is designed to manage different pets throughout the game. Each pet has its own information, leveling system, and bonding system. The system also includes a data structure for saving and loading pet progression.

PetManager manages each pet's name, description, level, EXP, and bond progression. It subscribes to bond increases while enabled to update the pet's EXP multiplier.

Pet Leveling System: Allows pets to gain EXP, level up, and carry over remaining EXP to the next level. Pets start at level 1 with a 100% EXP multiplier. The current testing requirement is 200 EXP per level, with a maximum level of 40. The formula for future level requirements is still a placeholder.

EXP Multiplier: Increases the amount of EXP earned based on the pet's bond progression.

Pet Bonding System: Tracks the bond percentage between the player and each pet, increasing EXP Multiplier when bond increases. Play adds 5 bond percentage points and petting adds 2. BondManager forwards these interactions to the current pet and logs its bond percentage.

Pet Data Saving: Converts pet information and progression into JSON format. Database saving and loading are still placeholders.

Rift Management: Adds a base RiftManager class that shows a rift on startup, hides it on completion, and awards EXP to the current pet. 
Includes win/loss outcomes and cooldown fields for future integration. A testing method logs the pet's EXP and level and respawns the rift after 5 seconds.

UI Navigation: UIManager switches between the home, rift, and bond screens, showing the selected screen and hiding the other two.

Code Documentation: Adds script header descriptions and XML comments for UI navigation, bond interactions, and rift behaviours.