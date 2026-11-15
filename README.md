# Fissure_Save_The_World
DDA and ITD y2s2 project

## Current Features
The pet management system is designed to manage different pets throughout the game. Each pet has its own information, leveling system, and bonding system. The system also includes a data structure for saving and loading pet progression.

Pet Management: Manages each pet's name, description, level, EXP, and bond progression.

Pet Leveling System: Allows pets to gain EXP, level up, and carry over remaining EXP to the next level.

EXP Multiplier: Increases the amount of EXP earned based on the pet's bond progression.

Pet Bonding System: Tracks the bond percentage between the player and each pet, increasing EXP Multiplier when bond increases.

Pet Data Saving: Converts pet information and progression into JSON format for saving and loading.

Rift Management: Adds a base RiftManager class that shows a rift on startup, hides it on completion, and awards EXP to the current pet. 
Includes win/loss outcomes and cooldown fields for future integration. A testing method logs the pet's EXP and level and respawns the rift after 5 seconds.