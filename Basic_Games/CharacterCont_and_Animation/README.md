# Character Controller and Animation

A third-person Unity prototype for practicing touch controls and character animation. Push the virtual joystick a little to walk, then farther to run. Jump while moving and watch the animation switch back to walking or running on landing.

## Run the demo

1. Clone [Game-Dev](https://github.com/Krmyldrm-01/Game-Dev) and open Unity Hub.
2. Add the folder `Basic_Games/CharacterCont_and_Animation` as a local project using Unity **6000.4.8f1**.
3. Open [SampleScene](Assets/Scenes/SampleScene.unity) and press **Play**.

## Controls

| Action | Touch or mouse input |
| --- | --- |
| Walk and run | Drag the on-screen joystick. Move farther from its center to run. |
| Stop | Release the joystick. |
| Jump | Tap or click the jump button while grounded. |
| Rotate the camera | Start a swipe or left-click drag on the right half of the screen, away from UI controls. |

## How movement drives animation

[PlayerMovementController](Assets/Scripts/PlayerMovementController.cs) moves the character through Unity's CharacterController with root motion disabled. In SampleScene, walking speed is 3 units per second and running speed is 6. Ground contact and joystick input determine which of the four Animator states is active.

[AnimatorParameters](Assets/Scripts/AnimatorParameters.cs) defines the parameters for idle, walking, running and jumping. [TouchCameraController](Assets/Scripts/TouchCameraController.cs) handles touch and mouse input and smoothly aligns the camera with the movement heading.
