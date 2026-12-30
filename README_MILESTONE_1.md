# KHARTOUM LIFE — Milestone 1 (Unity 6 LTS / Android)

## Included in Milestone 1
1. **Unity 6 LTS Project Configuration** (`ProjectSettings/`, `Packages/manifest.json`) configured for Android (IL2CPP, ARM64, Min SDK 24, Target SDK 35, Linear color space, URP).
2. **Player System**:
   - `PlayerController.cs`: Third-person `CharacterController` with Walk, Run, Sprint (stamina), Jump (coyote time + gravity), Crouch (smooth height + ceiling check), smooth camera-relative rotation, and `IInteractable` detection.
   - `PlayerAppearance.cs`: Modular outfit system supporting casual clothing and traditional Sudanese Jalabiya.
   - `SampleInteractable.cs`: Test interactable rack to toggle the Sudanese Jalabiya outfit.
3. **Third-Person Camera**:
   - `CameraController.cs`: Smooth damped follow, touch/mouse orbit, pitch clamping, and `SphereCast` wall collision avoidance.
4. **Android Touchscreen Controls**:
   - `VirtualJoystick.cs` (left-side multi-touch movement)
   - `TouchLookZone.cs` (right-side multi-touch camera rotation)
   - `TouchButton.cs` (Jump, Sprint Hold, Crouch, Interact)
   - `MobileHUDController.cs` (Stamina bar, Arabic/English interact prompts, Quality preset switcher)
   - `MobileInputProvider.cs` (Unified touch + Editor Keyboard/Mouse fallback)
5. **One-Click Editor Scene Builder**:
   - `KhartoumLifeMilestone1Setup.cs` (`Tools > KHARTOUM LIFE > Build Milestone 1 Scene & URP Presets`)

## How to Import & Run
1. Open **Unity Hub** and add the folder `/home/antigravity/KhartoumLife` using **Unity 6 LTS (`6000.0.32f1` or newer 6000.0.x)**.
2. Wait for Unity to import packages (`URP`, `Input System`, `TextMeshPro`, `Addressables`, `AI Navigation`).
   - If prompted to import TMP Essentials, click **Import TMP Essentials**.
3. In the top menu bar, click:
   **`Tools > KHARTOUM LIFE > Build Milestone 1 Scene & URP Presets`**
4. Press **Play**:
   - **Editor Keyboard/Mouse**: `WASD` to move, `Shift` to sprint, `Space` to jump, `C` to crouch, `E` to interact, **Right-Mouse Drag** to orbit camera.
   - **Unity Device Simulator / Android**: Use the on-screen Virtual Joystick, right-side Touch Look Zone, and Jump/Run/Crouch/Use buttons.
5. **Android Build**:
   - Open `File > Build Profiles`, switch to **Android**, and click **Build** or **Build And Run**.
