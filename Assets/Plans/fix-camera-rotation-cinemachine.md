# Project Overview
- Game Title: PJOne (TPS Character Control)
- High-Level Concept: A third-person action character controller where the player moves with WASD and aims with the mouse.
- Players: Single player.
- Target Platform: PC (Windows).
- Render Pipeline: URP (PC_RPAsset).
- Input System: New Input System.

# Game Mechanics
## Core Gameplay Loop
- The player controls a character from a third-person perspective.
- The camera follows the player and rotates based on mouse input.
- The player character should align its orientation with the camera's forward direction (especially for aiming).

## Controls and Input Methods
- Mouse Delta: Used for camera rotation (Look).
- WASD: Used for movement.

# UI
- N/A.

# Key Asset & Context
- **Main Camera**: Contains `CinemachineBrain`.
- **[Third Person Aim Camera]**: The Virtual Camera (VCam) using `CinemachineThirdPersonFollow` and `CinemachineThirdPersonAim`.
- **[Player]**: The root GameObject of the player character.
- **PlayerControls (InputActionAsset)**: Defines the "Look" action.

# Implementation Steps
1. **Disable Custom Camera Controller**: Disable the `CameraController` script on the `Main Camera` to allow Cinemachine to take full control of the camera transform without conflict.
   - Assigned role: developer
   - Dependencies: None
2. **Add Rotation Axes to VCam**: Add the `CinemachinePanTilt` component to the `[Third Person Aim Camera]` object. This component provides the necessary Yaw (Pan) and Pitch (Tilt) axes for rotation.
   - Assigned role: developer
   - Dependencies: None
3. **Configure Mouse Input**: Add the `CinemachineInputAxisController` component to the `[Third Person Aim Camera]` object.
   - Map the `Look` action (X) from the Input Action Asset to the `Pan` (Yaw) axis of the `CinemachinePanTilt` component.
   - Map the `Look` action (Y) from the Input Action Asset to the `Tilt` (Pitch) axis of the `CinemachinePanTilt` component.
   - Assigned role: developer
   - Dependencies: Step 2
4. **Fix Character Rotation (Alignment)**:
   - Since the user requested not to modify scripts, we will utilize the `CinemachineThirdPersonAim` component settings or add a `CinemachineRotateWithFollowTarget` component to the player if necessary.
   - However, the most effective way to align the character without script changes in this specific setup is to ensure the `CameraTarget` (the LookAt target) is properly oriented and the VCam's rotation is synchronized with the player's root via the 시네머신 설정.
   - Assigned role: developer
   - Dependencies: Step 3

# Verification & Testing
1. **Mouse Rotation**: In Play Mode, moving the mouse should rotate the camera around the player horizontally and vertically within limits.
2. **Character Alignment**: The character should be facing the direction the camera is looking (forward) when the game starts or when moving.
3. **No Conflict**: The console should not show warnings about multiple systems controlling the camera.
