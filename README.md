# Fissure_Save_The_World
DDA and ITD y2s2 project

## Current Features
The pet management system tracks pet ownership, progression, bonding, and the currently selected pet. Player and pet state is organized into `PlayerData` and `PetData` objects for use in memory during play.

**Game configuration.** On startup, `DatabaseManager` reads the shared `Config` node from Firebase Realtime Database and stores its three sections in `GameConfig`. Each gameplay manager checks its section in `Start()`. If the database read is still pending, the manager skips that startup load.

| Database path | Stored in | Settings |
| --- | --- | --- |
| `Config/Pet` | `GameConfig.Pet` | Base EXP required, EXP increase per level, maximum EXP multiplier percentage, and maximum level |
| `Config/Bond` | `GameConfig.Bond` | Bond gained from feeding or playing, and number of feeds per bond reward |
| `Config/Rift` | `GameConfig.Rift` | EXP reward, cooldown in seconds, and one-in-N drop chances for Gengar and Verity |

Player Setup. `PlayerManager` creates a default player with an empty username and Kiew at level 1, 0 EXP, a 100% EXP multiplier, and 0 bond. On startup, it loads the player's pet data into the inventory and equips Kiew. `PlayerManager` and `InventoryManager` use `DontDestroyOnLoad` and discard duplicate instances. The player can get a username on registering for an account.

Inventory. `InventoryManager` uses prefab assets as templates and tracks ownership through `PetData` records. Adding a pet temporarily instantiates its prefab so `PetManager.Awake()` can initialize its data. The inventory stores that data and destroys the temporary instance. Equipping a pet saves and destroys the previous instance, instantiates the selected prefab, and stores the new instance as `currentPet`. After login and on each pet swap, the inventory matches the saved record by pet name and restores level, EXP, multiplier, and bond on the live pet. The equipped pet persists across scene changes. Both gameplay managers read `InventoryManager.currentPet` to follow the selection. This removes the need for pre-placed pet GameObjects in the Home scene.

Pet Management: `PetManager` manages each pet's name, level, EXP, EXP multiplier, and bond progression. It updates its `PetData` snapshot when saving and applies supplied data when loading.

Pet Leveling System: Allows pets to gain EXP, level up, and carry over remaining EXP to the next level. Pets start at level 1 with a 100% EXP multiplier. It follows the formula: XP required for the first level + (XP increment x (current level - 1)), up to the configured maximum level.

EXP Multiplier: Increases the amount of EXP earned based on the pet's bond progression.

**Pet bonding.** Scan the Feed or Play card to spawn a grabbable bone or toy directly on the image. Feeding and playing increase bond and contribute to the EXP multiplier of the equipped pet. See [AR setup and testing](#ar-setup-and-testing).

Pet Animation System: `PetAnimationManager` uses a state machine to set Animator parameters for the idle, rift, feed, and play states. The shared Animator controller uses a clip from `oneJump.fbx` for Idle. The Kiew, Gengar, and Verity prefabs use the avatar from that model.

**Player data saving.** `PlayerManager.SaveCurrentPlayerData()` copies the equipped pet stats into the inventory and builds a player snapshot. The persistent `DatabaseManager` writes that snapshot as JSON to `Users/{userId}` in Firebase Realtime Database for the signed-in user. Registration saves the initial profile. Player data will be AutoSaved by `AutoSaveGame` according to how long the autosave time is set as.

QTE System: `RiftManager` raises `StartQTE` when a rift starts, and `QTEManager` responds by spawning a randomized number of buttons at random positions and intervals. Each `QTEButton` counts down its allowed press time, reports a hit or miss, and destroys itself. The QTE reports a win after all required buttons are pressed or a loss when a button is missed, then resets its progress for another request.

Rift Management: `RiftManager.StartRift()` starts a rift only when its cooldown has expired, instantiates the rift prefab, and requests a QTE. A win awards EXP to the current pet; a loss does not award EXP. A win has a chance to add pets for the players. The QTE outcome sets the result shown by `RiftUIManager`. The **Rift Won!** shows the current and maximum levels of the equipped pet, the EXP reward after applying the bond multiplier, and the EXP remaining until its next level. A loss opens the **Rift Lost!** panel.

**Scene navigation.** Home opens Inventory, Bond, Rift or Settings. Each has a button to return Home. Logging out from Settings returns the player to Auth.

**Authentication.** The persistent `AuthManager` handles registration, email and password sign-in, password resets, and sign-out. When Firebase reports a signed-in user after login or session restoration, `AuthManager` calls `DatabaseManager.LoadDataFromDatabase()`. The database manager reads `Users/{userId}`, deserializes the record, and passes it to `PlayerManager.LoadPlayerData()`. On sign-out it clears the login flag.

Authentication UI: `AuthUI` switches between login and registration panels and routes to Home when the login flag is set. That flag is set as soon as the database read is requested, so Home can open before the saved data arrives.

**Scene loading.** The persistent `SceneLoader` opens `Loading` and loads the named destination asynchronously. It allows activation once the timer has elapsed and loading reaches 90%. The Auth scene configures a one-second timer. The build includes Loading, Auth, Home, Rift, Bond, Settings, and Inventory.

## AR setup and testing

**Start in `Assets/Scenes/Auth.unity` using Unity 6000.3.27f1.** Sign in and open Bond or Rift from Home so the persistent managers and equipped pet are available. **The saved simulation environment contains one Rift card. Switch its image before testing Bond.**

### XR Simulation in the Editor

1. Enable **XR Simulation** for desktop under **Project Settings → XR Plug-in Management**. Select [Simulation Environment](<Assets/AR Environment/Simulation Environment.prefab>) in the XR Environment window.
2. Before entering Play Mode, open that prefab and select **Simulated Tracked Image**. Set **Image** to the exact texture from [ImageTrackingResources/Images](Assets/ImageTrackingResources/Images) listed below. XR Simulation matches the texture GUID, so a separately imported copy can fail to match. The saved physical size is 0.5 × 0.5 metres.
3. For both Bond cards at once, duplicate the simulated image, assign the other Bond texture and move the cards apart. Save the prefab. For one card at a time, switch the texture between runs.
4. Enter Play Mode from Auth, open the matching scene and face the card with the simulation camera. Expand **XR Origin → Trackables** in the Hierarchy to check for a tracked image and its Bond item.

| Scene | Texture | Library entry | Expected result |
|---|---|---|---|
| Bond | `Feed.jpeg` | `Feed` | Bone at the centre of the card |
| Bond | `Play.jpeg` | `Play` | Toy Rod at the centre of the card |
| Rift | `Rift.jpeg` | `Rift` | A newly detected card requests a rift and QTE |

### Scene and Inspector wiring

Keep **AR Session** and **XR Origin (AR Rig)** in both scenes. On XR Origin, enable **AR Tracked Image Manager** and leave **Tracked Image Prefab** empty. Both scripts subscribe to **Trackables Changed** in code. Use the libraries in [ImageTrackingResources](Assets/ImageTrackingResources) and keep the Bond entry names case-sensitive.

| Scene | Serialized Library | Max Number Of Moving Images | Script on XR Origin | Assign on the script |
|---|---|---:|---|---|
| Bond | `BondImageLibrary` | 2 | `BondImageTracking` | AR Tracked Image Manager on this rig and the scene BondManager |
| Rift | `RiftImageLibrary` | 1 | `RiftImageTracking` | AR Tracked Image Manager on this rig and the scene RiftManager |

**Bond.** On `BondManager`, assign [Bone](Assets/Prefabs/Bond/Bone.prefab) to **Food Item** and [Toy Rod](<Assets/Prefabs/Bond/Toy Rod.prefab>) to **Toy**. These fields supply the actual spawned prefabs. Keep the Screen Space Ray Interactor on the rig for dragging. Both items use XR Grab Interactable, AR Transformer and a kinematic Rigidbody. Disable gravity and Throw On Detach. Enable Retain Transform Parent so released items return to the tracked hierarchy.

- **Feed.** Drag the bone into the pet head collider. The bone should disappear and the food counter should advance. Look away during the 2-second cooldown and return after it ends. One replacement bone should appear when tracking resumes. When the count reaches `foodToIncreaseBond`, the pet gains `feedBondIncrease` bond and the count resets.
- **Play.** Move the toy for 3 cumulative seconds to earn the configured `playBondIncrease` reward. The timer resets and the same toy can earn another reward after a 5-second cooldown. Movement of the card can also count because the timer checks world position.
- **Tracking loss.** Bond hides children of the tracked image when tracking is lost and shows them again when tracking resumes.

**Rift.** Assign [Rift.prefab](Assets/Prefabs/Rift.prefab) to **Rift** on `RiftManager` and connect the scene QTEManager. The rift spawns at the manager position. The `riftCooldown` setting controls the time between rifts. Only newly added images request a rift, so keeping the card visible through the cooldown does not start another QTE.

## Game Setup

### To test, start from auth scene

### Required UIs

Place the controls on a Canvas and include an EventSystem in each interactive scene. Connect each button through its Inspector **On Click** event.

| Scene and UI | Required controls and setup |
| --- | --- |
| Auth; Login panel | Assign email and password input fields and an error text label to `AuthUI`. Wire buttons to `Login()`, `ForgetPassword()`, and `GoToRegister()`. |
| Auth; Registration panel | Assign username, email, password, and confirm password fields plus a separate error label to `AuthUI`. Wire buttons to `Register()` and `GoToLogin()`. |
| Loading; Status screen | Show a infinite loading animation. |
| Home; Main menu | Connect the Rift, Bond, Inventory, and Settings buttons to `HomeUIManager`. |
| Inventory; Pet selection | Use `PetInventoryUIManager` for buttons to add Gengar or Verity, equip an owned Kiew, Gengar, or Verity, and return Home. |
| Settings | Attach Logout, Go Home and Quit Game to `SettingsUIManager` |
| Bond; Pet interactions | Connect Go Home to `BondUIManager`. Assign the scene BondManager and the four text labels for elapsed and required movement time and current and required food. |
| Rift; Rift controls and QTE | Connect Go Home to `RiftUIManager`. Assign the Canvas child `QTESpawnArea` and the QTE button prefab to `QTEManager` so timed buttons appear inside the play area. On `RiftUIManager`, assign the win and loss panels and the four TextMeshPro labels for current level, maximum level, EXP gained, and EXP to next level. |

### Components and GameObjects
Assign the following components and references. 
- `PlayerManager` needs an `InventoryManager` reference. Its GameObject is configured to persist across scene loads.
- `InventoryManager` takes pet prefab assets from the Project window in its Pet List. Each prefab needs a `PetManager` with a unique `petName`.
- `RiftManager`: Assign the rift prefab and the `QTEManager` component, then set the EXP reward, cooldown and pet drop chances under `Config/Rift` in Firebase.
- `QTEManager`: Assign the `RiftManager` component, the UI `RectTransform` that defines the button spawn area, and the QTE button prefab. The prefab must have a `RectTransform`, a Unity `Button`, and the `QTEButton` component. Set the minimum and maximum press durations and spawn intervals in seconds, and set the minimum and maximum button counts.
- `BondManager` belongs in the Bond scene. Assign the Toy and Food prefabs and configure the required movement time and cooldowns in the Inspector. Set feeds per reward and bond rewards under `Config/Bond` in Firebase.
- Attach `HomeUIManager`, `BondUIManager`, `RiftUIManager`, `SettingsUIManager` to GameObjects in their respective scenes and connect their actions to the UI buttons. Assign the local `BondManager` or `RiftManager` on the corresponding UI component. Each UI manager finds the persistent scene loader at startup.
- Add `AuthManager` and `DatabaseManager` to persistent GameObjects in Auth. Assign the player and database manager references on `AuthManager`.
- On `AuthUI`, assign both panels, their TextMeshPro input fields, and their error text fields. The UI passes these fields to the auth methods and finds `AuthManager` and `SceneLoader` at startup.
- Add `SceneLoader` to a root GameObject in Auth and set the loading delay. Its GameObject persists between scenes.
- Add `AutoSaveGame` to a root GameObject and set its saving time. Its GameObject persists between scenes.

### Required Prefabs
- `Food`: Use a `FoodManager`, a kinematic Rigidbody, a solid Sphere Collider for grabbing (radius 0.1) and a second Sphere Collider with **Is Trigger** enabled for feeding (radius 0.2). Assign the `Pet` tag to the pet GameObject that owns the receiving collider.
- `Toy`: Assign the prefab with a `ToyManager` component to the Bond scene `BondManager`.
- `QTEButton`: Use a TextMeshPro Button and assign the QTEButton script.
- `Pets`: Assign the `petManager` component, `petAnimationController` component and the `animator` component with the `petAnimation` animator controller. On Kiew, Gengar and Verity, keep the receiving collider tagged `Pet` and its Rigidbody kinematic so grabbed items cannot push the head collider away.