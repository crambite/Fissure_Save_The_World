# Fissure_Save_The_World
DDA and ITD y2s2 project

## Current Features
The pet management system tracks pet ownership, progression, bonding, and the currently selected pet. Player and pet state is organized into `PlayerData` and `PetData` objects for use in memory during play. `AuthManager` serializes `PlayerData` to Firebase Realtime Database during registration and loads it during login or session restoration.

Player Setup: `PlayerManager` creates the default player `crambite (changable in inspector)` with Doggo at level 1, 0 EXP, a 100% EXP multiplier, and 0 bond. On startup, it loads the player's pet data into the inventory and selects Doggo.

Inventory: `InventoryManager` tracks available pets and owned pets, loads pet progression from `PetData`, and raises `SwapCurrentPet` when the selected pet changes. Bond and rift managers follow that event to act on the selected pet.

Pet Management: `PetManager` manages each pet's name, level, EXP, EXP multiplier, and bond progression. It updates its `PetData` snapshot when saving and applies supplied data when loading.

Pet Leveling System: Allows pets to gain EXP, level up, and carry over remaining EXP to the next level. Pets start at level 1 with a 100% EXP multiplier. The current testing requirement is 200 EXP per level, with a maximum level of 40. The formula for future level requirements is still a placeholder.

EXP Multiplier: Increases the amount of EXP earned based on the pet's bond progression.

Pet Bonding System: Tracks the bond percentage between the player and each pet, increasing the EXP multiplier when bond increases. Playing adds 5 bond percentage points and petting adds 2. `BondManager` applies these interactions to the currently selected pet.

Pet Animation System: `PetAnimationManager` uses a state machine to set Animator parameters for the idle, rift, pet, and play states. The system is currently a wireframe, and blank animation clips are being used to test state changes before finished pet animations are added.

Player Data Saving: `PlayerManager.SaveData()` collects the current data for owned pets into a `PlayerData` object. `AuthManager` saves the serialized `PlayerData` JSON to Firebase Realtime Database during registration and retrieves it during login or when Firebase restores an existing authentication session.

QTE System: `RiftManager` raises `StartQTE` when a rift starts, and `QTEManager` responds by spawning a randomized number of buttons at random positions and intervals. Each `QTEButton` counts down its allowed press time, reports a hit or miss, and destroys itself. The QTE reports a win after all required buttons are pressed or a loss when a button is missed, then resets its progress for another request.

Rift Management: `RiftManager.StartRift()` starts a rift only when its cooldown has expired, activates the rift GameObject, and requests a QTE. When the QTE ends, the rift is hidden. A win awards EXP to the current pet; a loss does not award EXP. The rift manager uses the QTE outcome event to receive the result.

UI Navigation: `UIManager` switches between the home, rift, and bond screens and provides save and pet acquisition button actions.

Authentication: `AuthManager` registers accounts, signs in existing accounts, handles password reset requests, and listens for Firebase authentication state changes. Firebase can restore a previous session, so the auth state listener loads the player's database data without requiring another manual login.

Authentication UI: `AuthUI` switches between login and registration panels and routes to Home when `AuthManager` reports that the player data has loaded.

Scene Loading: `SceneLoader` persists between scenes, opens the Loading scene, and asynchronously loads the requested destination. The Build Settings order is Loading at index 0, Auth at index 1, and Home (`ProofOfConcept`) at index 2.

## Known Limitations

- Scene transition: The Auth scene loads retrieved data into its `PlayerManager`, then transitions to Home. Home has a separate `PlayerManager` that initializes its own default data, and the loaded data is not transferred between them yet.

## Unity Inspector

### Components and GameObjects
Assign the following components and references. 
- `AuthManager` and `AuthUI` must be on the same GameObject because `AuthUI` requires `AuthManager`.
- `PlayerManager`: Add to the Player GameObject in each scene, set its username, and assign that scene's `InventoryManager`. Auth and Home currently use separate instances.
- `InventoryManager`: Assign the GameObjects of pets.
- `RiftManager`: Assign the rift GameObject, the `InventoryManager` component and `QTEManager` component.
- `QTEManager`: Assign the `RiftManager` component, the UI `RectTransform` that defines the button spawn area, and the QTE button prefab. The prefab must have a `RectTransform`, a Unity `Button`, and the `QTEButton` component. Set the minimum and maximum press durations and spawn intervals in seconds, and set the minimum and maximum button counts.
- `BondManager`: Assign the `InventoryManager` component so it can follow current pet changes.
- `UIManager`: Assign the `PlayerManager` component, the home, rift, and bond UI GameObjects.
- `AuthManager`: Add to the same GameObject as `AuthUI`. Assign the Auth scene `PlayerManager`, login and registration input fields, and error text fields.
- `AuthUI`: Assign the `SceneLoader` component and the login and registration panel GameObjects.
- `SceneLoader`: Assign it to the `AuthUI` component. Its GameObject persists between scenes.

### Required Prefabs
- `QTEButton`: Use a TextMeshPro Button and assign the QTEButton script.

## TODO
- Rework `InventoryManager` to use prefab items instead of inspector references and preserve across the scenes.
- Rework `PlayerManager` to preserve across the scenes.
- Split `RiftManager` and `BondManager` of to their own scenes.
- Update `SceneLoader` to work accross all scenes and display the loading screen for abit evven if the requested has already loaded.
- Preserve player's last selected pet as the current pet instead of defulting to `doggo`.
- Polish `AuthManager` to be less confusing