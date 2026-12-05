# Fissure_Save_The_World
DDA and ITD y2s2 project

## Current Features
The pet management system tracks pet ownership, progression, bonding, and the currently selected pet. Player and pet state is organized into `PlayerData` and `PetData` objects for use in memory during play.

Player Setup. `PlayerManager` creates a default player with an empty username and Kiew at level 1, 0 EXP, a 100% EXP multiplier, and 0 bond. On startup, it loads the player's pet data into the inventory and equips Kiew. `PlayerManager` and `InventoryManager` use `DontDestroyOnLoad` and discard duplicate instances. The player can get a username on registering for an account.

Inventory. `InventoryManager` uses prefab assets as templates and tracks ownership through `PetData` records. Adding a pet temporarily instantiates its prefab so `PetManager.Awake()` can initialize its data. The inventory stores that data and destroys the temporary instance. Equipping a pet saves and destroys the previous instance, instantiates the selected prefab, and stores the new instance as `currentPet`. After login and on each pet swap, the inventory matches the saved record by pet name and restores level, EXP, multiplier, and bond on the live pet. The equipped pet persists across scene changes. Both gameplay managers read `InventoryManager.currentPet` to follow the selection. This removes the need for pre-placed pet GameObjects in the Home scene.

Pet Management: `PetManager` manages each pet's name, level, EXP, EXP multiplier, and bond progression. It updates its `PetData` snapshot when saving and applies supplied data when loading.

Pet Leveling System: Allows pets to gain EXP, level up, and carry over remaining EXP to the next level. Pets start at level 1 with a 100% EXP multiplier. The current testing requirement is 200 EXP per level, with a maximum level of 40. The formula for future level requirements is still a placeholder.

EXP Multiplier: Increases the amount of EXP earned based on the pet's bond progression.

**Pet bonding.** Play spawns one toy. After 3 cumulative seconds of toy movement, the toy despawns and the equipped pet gains 5 bond points. Removing the toy early cancels the session. Feed is available immediately, then has a 2-second cooldown after each accepted feed. Every third feed grants 2 bond points and resets the food counter. Both rewards contribute to the pet's EXP multiplier.

Pet Animation System: `PetAnimationManager` uses a state machine to set Animator parameters for the idle, rift, feed, and play states. The shared Animator controller uses a clip from `oneJump.fbx` for Idle. The Kiew, Gengar, and Verity prefabs use the avatar from that model.

**Player data saving.** `PlayerManager.SaveCurrentPlayerData()` copies the equipped pet stats into the inventory and builds a player snapshot. The persistent `DatabaseManager` writes that snapshot as JSON to `Users/{userId}` in Firebase Realtime Database for the signed-in user. Registration saves the initial profile. Player data will be AutoSaved by `AutoSaveGame` according to how long the autosave time is set as.

QTE System: `RiftManager` raises `StartQTE` when a rift starts, and `QTEManager` responds by spawning a randomized number of buttons at random positions and intervals. Each `QTEButton` counts down its allowed press time, reports a hit or miss, and destroys itself. The QTE reports a win after all required buttons are pressed or a loss when a button is missed, then resets its progress for another request.

Rift Management: `RiftManager.StartRift()` starts a rift only when its cooldown has expired, activates the rift GameObject, and requests a QTE. When the QTE ends, the rift is hidden. A win awards EXP to the current pet; a loss does not award EXP. The QTE outcome sets the result shown by `RiftUIManager`. The **Rift Won!** shows the current and maximum levels of the equipped pet, the configured base EXP reward, and the EXP remaining until its next level. A loss opens the **Rift Lost!** panel.

**Scene navigation.** Home opens Inventory, Bond, or Rift. Each has a button to return Home. Logging out from Home returns the player to Auth.

**Authentication.** The persistent `AuthManager` handles registration, email and password sign-in, password resets, and sign-out. When Firebase reports a signed-in user after login or session restoration, the manager reads `Users/{userId}` and passes the result to `PlayerManager.LoadPlayerData()`. On sign-out it clears the login flag.

Authentication UI: `AuthUI` switches between login and registration panels and routes to Home when `AuthManager` reports that the player data has loaded.

**Scene loading.** The persistent `SceneLoader` opens `Loading`, yields one frame, then loads the named destination asynchronously. It allows activation once the timer has elapsed and loading reaches 90%. The Auth scene configures a one-second timer. The build includes Loading, Auth, Home, Rift, Bond, and Inventory.

## Unity Inspector

### Start in Auth scene

### Required UIs

Place the controls on a Canvas and include an EventSystem in each interactive scene. Connect each button through its Inspector **On Click** event.

| Scene and UI | Required controls and setup |
| --- | --- |
| Auth; Login panel | Assign email and password input fields and an error text label to `AuthUI`. Wire buttons to `Login()`, `ForgetPassword()`, and `GoToRegister()`. |
| Auth; Registration panel | Assign username, email, password, and confirm password fields plus a separate error label to `AuthUI`. Wire buttons to `Register()` and `GoToLogin()`. |
| Loading; Status screen | Show a infinite loading animation. |
| Home; Main menu | Connect the Rift, Bond, Inventory, and Logout buttons to `HomeUIManager`. |
| Inventory; Pet selection | Use `PetInventoryUIManager` for buttons to add Gengar or Verity, equip an owned Kiew, Gengar, or Verity, and return Home. |
| Bond; Pet interactions | Connect Play, Despawn Toy, Feed, and Home to `BondUIManager`. Assign the scene BondManager and the four text labels for elapsed and required movement time and current and required food. |
| Rift; Rift controls and QTE | Connect Spawn Rift and Home to `RiftUIManager`. Assign the Canvas child `QTESpawnArea` and the QTE button prefab to `QTEManager` so timed buttons appear inside the play area. On `RiftUIManager`, assign the win and loss panels and the four TextMeshPro labels for current level, maximum level, EXP gained, and EXP to next level. |

### Testing toy play in the Unity Editor

In Play Mode, press **Play** in the Bond UI. Select the spawned toy in the Hierarchy, switch to **Scene view**, and drag it with the Move tool. For now, you must move the toy manually this way. Only frames in which its position changes count toward the timer. You can pause and resume dragging until the displayed time reaches 3 seconds.

### Components and GameObjects
Assign the following components and references. 
- `PlayerManager` needs an `InventoryManager` reference. Its GameObject is configured to persist across scene loads.
- `InventoryManager` takes pet prefab assets from the Project window in its Pet List. Each prefab needs a `PetManager` with a unique `petName`.
- `RiftManager`: Assign the rift GameObject and the `QTEManager` component, then set the EXP reward and cooldown.
- `QTEManager`: Assign the `RiftManager` component, the UI `RectTransform` that defines the button spawn area, and the QTE button prefab. The prefab must have a `RectTransform`, a Unity `Button`, and the `QTEButton` component. Set the minimum and maximum press durations and spawn intervals in seconds, and set the minimum and maximum button counts.
- `BondManager` belongs in the Bond scene. Assign the Toy prefab and configure the required movement time, feeds per reward, feed cooldown, and bond rewards.
- Attach `HomeUIManager`, `BondUIManager`, and `RiftUIManager` to GameObjects in their respective scenes and connect their actions to the UI buttons. Assign the local `BondManager` or `RiftManager` on the corresponding UI component. Each UI manager finds the persistent scene loader at startup.
- Add `AuthManager` and `DatabaseManager` to persistent GameObjects in Auth. Assign the player and database manager references on `AuthManager`.
- On `AuthUI`, assign both panels, their TextMeshPro input fields, and their error text fields. The UI passes these fields to the auth methods and finds `AuthManager` and `SceneLoader` at startup.
- Add `SceneLoader` to a root GameObject in Auth and set the loading delay. Its GameObject persists between scenes.
- Add `AutoSaveGame` to a root GameObject and set its saving time. Its GameObject persists between scenes.

### Required Prefabs
- `Toy`: Assign the prefab with a `ToyManager` component to the Bond scene `BondManager`.
- `QTEButton`: Use a TextMeshPro Button and assign the QTEButton script.

## TODO
- Preserve player's last selected pet as the current pet instead of defaulting to `Kiew`.