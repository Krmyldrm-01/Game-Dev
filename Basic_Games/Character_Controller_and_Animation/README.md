# Character Controller and Animation

## Project Overview

A mobile-oriented Unity prototype for learning how joystick input, `CharacterController` movement, and Animator transitions work together. The public source includes the sample scene, gameplay scripts, Animator controller, and Unity project configuration. The scene requires third-party assets restored locally before it can run as shown in the original project.

## Gameplay

Drag the on-screen joystick to move the character. Small inputs are filtered by a dead zone. Pushing beyond 80% of the joystick range switches from walking to running. Press **Jump** while grounded to jump. The Animator switches among idle, walking, running, and airborne states using the movement controller's boolean parameters.

## Play Mode Screenshots

![Landscape Device Simulator preview with the joystick on the left and the Jump button on the right](Screenshots/mobile-controls.png)

**Mobile controls.** Unity's Device Simulator shows the landscape layout, with the movement joystick on the left and the **Jump** button on the right. This preview uses the local test scene's closer camera framing.

![Unity Animator with IsJumping enabled and the airborne character visible in the Game view](Screenshots/jump-animator.png)

**Jump and Animator state.** The Game view shows the character airborne after pressing **Jump**. The Animator shows `IsJumping` enabled and the transition into the Jump state.

In Unity `6000.4.8f1` Play Mode, dragging the joystick moved the character, and pressing **Jump** triggered the airborne state.

## Script Architecture

| Component | Responsibility |
| --- | --- |
| [PlayerMovementController](Assets/Scripts/PlayerMovementController.cs) | Reads the joystick, moves through `CharacterController.Move`, handles gravity and jumping, and updates the Animator. |
| [AnimatorParameters](Assets/Scripts/AnimatorParameters.cs) | Defines the parameter names shared with the [Animator controller](Assets/Animation/Player/Player.controller). |
| [TouchCameraController](Assets/Scripts/TouchCameraController.cs) | Provides an optional camera component using the Input System's Enhanced Touch API, with a mouse-drag fallback in the Unity Editor. It is not attached in the published sample scene. |

The sample scene uses an on-screen button wired to `Jump()`. Movement is driven by the controller, with Animator root motion disabled. The touch camera component, when configured, forwards horizontal turns to the movement controller and smooths the camera's yaw.

## Setup

Use Unity `6000.4.8f1`. Core package versions, including Input System `1.19.0` and URP `17.4.0`, are declared in [Packages/manifest.json](Packages/manifest.json).

1. Before opening the project, restore [Joystick Pack](https://assetstore.unity.com/packages/tools/input-management/joystick-pack-107631) under `Assets/Joystick Pack`. The sample scene uses the `Fixed Joystick` prefab and the movement script depends on its `Joystick` base class.
2. Restore the locally licensed [Mixamo](https://www.mixamo.com/) files. The sample scene references `Assets/Animation/Player/Drunk Idle.fbx`. The Animator references `Idle.anim`, `Walk.anim`, `Run.anim`, and `Jump.anim` in `Assets/Animation/Player`. The original project also includes `The Boss.fbx`, the other motion FBX files, and character materials under `Assets/Materials/Player`.
3. Add this directory in Unity Hub. Import **TMP Essential Resources** from **Window → TextMeshPro** so the jump button can resolve its font. The project does not require the TextMesh Pro examples or the Unity Starter Assets samples.
4. Open [SampleScene](Assets/Scenes/SampleScene.unity) and enter Play mode. If you imported fresh copies of the assets, use the Inspector to reconnect the character, joystick, and animation clips where Unity reports missing references.

To reproduce the original setup from an existing local copy, copy the dependency assets together with their original `.meta` files before opening Unity. This preserves the asset IDs used by the scene and Animator. The third-party files are installed locally under their respective terms.
