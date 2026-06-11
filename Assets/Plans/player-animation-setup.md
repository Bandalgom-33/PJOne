# Project Overview
- **Game Title**: Project One (PJOne)
- **High-Level Concept**: A 3D Third-Person Action/Shooter game featuring responsive movement, camera control, and tactical combat.
- **Players**: Single-player
- **Inspiration / Reference Games**: TPS Action/Shooter games (e.g., Resident Evil, Max Payne)
- **Tone / Art Direction**: Realistic/Tactical (using 3D Soldier/Swat models)
- **Target Platform**: PC (StandaloneWindows64)
- **Screen Orientation / Resolution**: Landscape (1920x1080)
- **Render Pipeline**: Custom Render Pipeline (`PC_RPAsset`)

# Game Mechanics
## Core Gameplay Loop
- Players navigate through 3D environments, encounter target enemies, perform attacks (combat checks using OverlapBox), and avoid hazards or enemy damage while managing their health bar.
## Controls and Input Methods
- **WASD / Movement**: Left stick or Keyboard WASD inputs managed through `PlayerInput` and cached in the static `InputManager`.
- **Sprint**: Holds Left Shift to run faster.
- **Jump**: Spacebar to jump using a physics-calculated vertical velocity formula.
- **Attack (Melee)**: Left Click to perform a melee attack.
- **Aim / Zoom**: Right Click to aim/zoom the Cinemachine camera.
- **Shoulder Switch**: Tab key to toggle left/right camera shoulder positions.

# UI
- **HUD Canvas**: Player HP Bar billboard canvas positioned above the player or on the HUD (`HpCanvas`).
- **GameOver UI**: Displays on player defeat.

# Key Asset & Context
1. **Animator Controller**: `Assets/_Project/02_Animations/PlayerAnimator.controller` (to be created)
2. **Animation Clips**: Loaded from FBX files under `Assets/Model/`
   - Idle: `Assets/Model/Swat@Rifle Idle.fbx`
   - Walk Forward: `Assets/Model/walking.fbx`
   - Walk Backward: `Assets/Model/walking backwards.fbx`
   - Strafe Left/Right: `Assets/Model/strafe (2).fbx`, `Assets/Model/strafe.fbx`
   - Sprint: `Assets/Model/rifle run.fbx`
   - Jump: `Assets/Model/jump forward.fbx`
   - Attack (Melee): We will configure an `Attack` state in the Animator Controller. Since we currently only have a `firing rifle` animation in `Assets/Model/`, we will use it as a temporary placeholder for the melee animation (representing a weapon strike or melee recoil) or let the user swap in a dedicated melee FBX motion in the state slot.
3. **Scripts to Modify**:
   - `Assets/_Project/01_Scripts/Character/PlayerMovement.cs`
   - `Assets/_Project/01_Scripts/Combat/PlayerCombat.cs`

---

# Implementation Steps

### Step 1: Create the Player Animator Controller & Configure State Machine
- **Description**: 
  - Create a new Animator Controller at `Assets/_Project/02_Animations/PlayerAnimator.controller`.
  - Open the Animator window and add parameters:
    - `MoveX` (Float) - Left/Right input
    - `MoveY` (Float) - Forward/Backward input
    - `IsSprint` (Bool) - Sprint state
    - `IsGrounded` (Bool) - Character Controller grounded state
    - `Attack` (Trigger) - Melee attack state trigger
  - Create a **2D Blend Tree** state called `Locomotion`:
    - Set Blend Type to **2D Simple Directional** using parameters `MoveX` and `MoveY`.
    - Map the following motions:
      - `(0, 0)` -> `Swat@Rifle Idle`
      - `(0, 1)` -> `walking` (Walk forward)
      - `(0, -1)` -> `walking backwards` (Walk backward)
      - `(1, 0)` -> `strafe` (Strafe right)
      - `(-1, 0)` -> `strafe (2)` (Strafe left)
  - Create an **Attack** (Melee) state and link it from `Any State` or `Locomotion`:
    - Transition condition: `Attack` trigger.
    - Set transition duration to `0.1s` and enable `Has Exit Time` on the return transition back to `Locomotion` to ensure the attack animation completes cleanly.
    - Assign a placeholder attack motion (e.g. `firing rifle` or a custom strike) to this state.
  - Assign the created Animator Controller to the `Animator` component on the `Player` GameObject in the scene.
- **Assigned role**: developer
- **Dependencies**: None
- **Parallelizable**: No

### Step 2: Refactor Input Retrieval and Consolidate Animation parameters in `PlayerMovement.cs`
- **Description**:
  - Add `_animator` component reference in `PlayerMovement.Awake()`.
  - Cache the input in `Update()` once: `_movementInput = InputManager.Movement` and `_isSprint = InputManager.IsSprint`.
  - Refactor `Move()` to use the cached `_movementInput` and `_isSprint` variables, removing redundant `InputManager` calls.
  - Create a single, consolidated method: `private void UpdateAnimationParameters()` to update `MoveX`, `MoveY`, `IsSprint`, and `IsGrounded`.
  - Call this method at the end of `Update()`.
- **Assigned role**: developer
- **Dependencies**: Step 1
- **Parallelizable**: No

### Step 3: Connect Melee Attack Trigger in `PlayerCombat.cs`
- **Description**:
  - Cache the `_animator` component in `PlayerCombat.Awake()`.
  - In `Update()`, inside the attack condition (when `InputManager.IsAttack` is triggered), call `_animator.SetTrigger("Attack")` to play the melee attack animation alongside the physical damage calculation.
- **Assigned role**: developer
- **Dependencies**: Step 1, Step 2
- **Parallelizable**: Yes

---

# Verification & Testing

### 1. Animation State Checks
- Verify in the Animator Controller window that `MoveX` and `MoveY` blend correctly in the 2D Blend Tree.
- Select the `Player` GameObject in Play Mode and monitor parameter values as you move.

### 2. Movement & Sprint Verification
- **Idle**: Ensure the Swat character is in a stable rifle idle pose when standing still.
- **WASD Movement**: Walk forward, backward, and strafe left/right to ensure the character blends correctly to walking and strafe states.
- **Sprint**: Hold Shift while moving to verify the character transitions into the sprint animation and speeds up.
- **Jump**: Press Space to verify the character jumps and updates `IsGrounded` correctly (falling/grounded transitions).

### 3. Attack (Melee) Verification
- Click Left Mouse Button to trigger the melee attack.
- Verify the animation plays instantly, interrupts other states gracefully, and returns back to the appropriate locomotion state once completed.
- Ensure no null references or console errors are generated.
