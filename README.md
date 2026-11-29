# Fissure_Save_The_World
DDA and ITD y2s2 project

## Current Features
The pet management system tracks pet ownership, progression, bonding, and the currently selected pet. Player and pet state is organized into `PlayerData` and `PetData` objects for use in memory during play. `AuthManager` serializes `PlayerData` to Firebase Realtime Database during registration and loads it during login or session restoration.

Player Setup. `PlayerManager` creates a default player with an empty username and Doggo at level 1, 0 EXP, a 100% EXP multiplier, and 0 bond. On startup, it loads the player's pet data into the inventory and equips Doggo. `PlayerManager` and `InventoryManager` use `DontDestroyOnLoad` and discard duplicate instances. The player can get a username on registering for an account.

Inventory. `InventoryManager` uses prefab assets as templates and tracks ownership through `PetData` records. Adding a pet temporarily instantiates its prefab so `PetManager.Awake()` can initialize its data. The inventory stores that data and destroys the temporary instance. Equipping a pet saves and destroys the previous instance, instantiates the selected prefab, and stores the new instance as `currentPet`. The equipped pet persists across scene changes. Both gameplay managers read `InventoryManager.currentPet` to follow the selection. This removes the need for pre-placed pet GameObjects in the Home scene.

Pet Management: `PetManager` manages each pet's name, level, EXP, EXP multiplier, and bond progression. It updates its `PetData` snapshot when saving and applies supplied data when loading.

Pet Leveling System: Allows pets to gain EXP, level up, and carry over remaining EXP to the next level. Pets start at level 1 with a 100% EXP multiplier. The current testing requirement is 200 EXP per level, with a maximum level of 40. The formula for future level requirements is still a placeholder.

EXP Multiplier: Increases the amount of EXP earned based on the pet's bond progression.

Pet Bonding System: Tracks the bond percentage between the player and each pet, increasing the EXP multiplier when bond increases. Playing adds 5 bond percentage points and petting adds 2. `BondManager` applies these interactions to the currently selected pet.

Pet Animation System: `PetAnimationManager` uses a state machine to set Animator parameters for the idle, rift, pet, and play states. The system is currently a wireframe, and blank animation clips are being used to test state changes before finished pet animations are added.

Player Data Saving. `PlayerManager.SavePlayerData()` updates the equipped pet's inventory record and collects the owned pets into a `PlayerData` object. `AuthManager` saves the serialized `PlayerData` JSON to Firebase Realtime Database during registration and retrieves it during login or when Firebase restores an existing authentication session.

QTE System: `RiftManager` raises `StartQTE` when a rift starts, and `QTEManager` responds by spawning a randomized number of buttons at random positions and intervals. Each `QTEButton` counts down its allowed press time, reports a hit or miss, and destroys itself. The QTE reports a win after all required buttons are pressed or a loss when a button is missed, then resets its progress for another request.

Rift Management: `RiftManager.StartRift()` starts a rift only when its cooldown has expired, activates the rift GameObject, and requests a QTE. When the QTE ends, the rift is hidden. A win awards EXP to the current pet; a loss does not award EXP. The rift manager uses the QTE outcome event to receive the result.

**Scene navigation.** Home, Bond, and Rift are separate scenes. Home opens Bond or Rift and provides a Save Game action. Bond lets players add Cat or Rabbit, switch between owned pets, play with or pet the equipped pet, save, and return Home. Rift provides actions to start a rift and return Home. The Home and Bond save buttons update the in-memory player data.

Authentication: `AuthManager` registers accounts, signs in existing accounts, handles password reset requests, and listens for Firebase authentication state changes. Firebase can restore a previous session, so the auth state listener loads the player's database data without requiring another manual login.

Authentication UI: `AuthUI` switches between login and registration panels and routes to Home when `AuthManager` reports that the player data has loaded.

**Scene loading.** The persistent `SceneLoader` opens `Loading`, yields one frame, then loads the named destination asynchronously. It allows activation once the timer has elapsed and loading reaches 90%. The Auth scene configures a one-second timer. The build includes Loading, Auth, Home, Rift, and Bond.

## Known Limitations

- The equip path saves the outgoing pet's progression in memory. Applying saved progression to the newly spawned pet is still pending.

## Unity Inspector

### Components and GameObjects
Assign the following components and references. 
- `AuthManager` and `AuthUI` must be on the same GameObject because `AuthUI` requires `AuthManager`.
- `PlayerManager` needs an `InventoryManager` reference. Its GameObject is configured to persist across scene loads.
- `InventoryManager` takes pet prefab assets from the Project window in its Pet List. Each prefab needs a `PetManager` with a unique `petName`.
- `RiftManager`: Assign the rift GameObject and the `QTEManager` component, then set the EXP reward and cooldown.
- `QTEManager`: Assign the `RiftManager` component, the UI `RectTransform` that defines the button spawn area, and the QTE button prefab. The prefab must have a `RectTransform`, a Unity `Button`, and the `QTEButton` component. Set the minimum and maximum press durations and spawn intervals in seconds, and set the minimum and maximum button counts.
- `BondManager` belongs in the Bond scene. Set the play and pet bond increases (currently 5 and 2).
- Attach `HomeUIManager`, `BondUIManager`, and `RiftUIManager` to GameObjects in their respective scenes and connect their actions to the UI buttons. Assign the local `BondManager` or `RiftManager` on the corresponding UI component. Each UI manager finds the persistent scene loader at startup.
- `AuthManager`: Add to the same GameObject as `AuthUI`. Assign the Auth scene `PlayerManager`, login and registration input fields, and error text fields.
- `AuthUI`: Assign the `SceneLoader` component and the login and registration panel GameObjects.
- `SceneLoader`: Assign it to the `AuthUI` component. Its GameObject persists between scenes.

### Required Prefabs
- `QTEButton`: Use a TextMeshPro Button and assign the QTEButton script.

## TODO
- Apply owned `PetData` when equipping a newly spawned pet.
- Preserve player's last selected pet as the current pet instead of defaulting to `Doggo`.
- Polish `AuthManager` to be less confusing
