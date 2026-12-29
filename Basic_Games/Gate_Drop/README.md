# Gate Drop

## Project Overview

Gate Drop is a small 3D Unity prototype built to learn raycasting through a hands-on interaction. A mouse click selects a gate in the scene, and removing that gate lets a physics-driven ball continue down a chute.

## Gameplay

The ball starts above the chute and drops under gravity. Left-click each red gate in the Game view to clear the path to the green platform at the bottom. Stop and restart Play mode to reset the scene.

## Learning Objectives

- Read mouse input with Unity's new Input System and convert screen coordinates to a ray in world space.
- Use a physics raycast, a layer mask, and hit data to select scene objects.
- Combine raycast-driven interaction with gravity and collider-based physics.
- Assign input, hit detection, and obstacle behavior to separate Unity components.

## Core Mechanics

- **Clickable gates.** The two red gates in `SampleScene` use `BoxCollider` components and belong to the `Obstacle` layer. Each gate has an `ObstacleController` that destroys its GameObject when asked to remove it.
- **Physics-driven ball.** The ball uses a dynamic `Rigidbody` with gravity enabled and a `SphereCollider`. The chute, guides, and gates use colliders to shape its path. Removing a gate removes its collider along with the GameObject, allowing the ball to continue under gravity.

## Technologies Used

| Technology | Role |
| --- | --- |
| Unity `6000.4.8f1` | Editor version recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) |
| C# and `MonoBehaviour` | Gameplay components and Inspector-assigned references |
| Unity Input System `1.19.0` | Direct mouse polling through `Mouse.current` |
| Unity 3D Physics | Raycasts, `Rigidbody` simulation, and colliders |
| Universal Render Pipeline `17.4.0` | Rendering for the sample scene |

Package versions are defined in [the Unity package manifest](Packages/manifest.json).

## Raycast System

1. `InputController.Update()` checks that `Mouse.current` is available. When `leftButton.wasPressedThisFrame` is true, it reads `Mouse.current.position.ReadValue()` and passes the screen coordinates to `RaycastController.ShootRay()`.
2. `RaycastController` calls `Camera.ScreenPointToRay()` on the camera assigned in the Inspector. Unity projects the screen point into the 3D scene as a `Ray` with an origin and a direction.
3. `Physics.Raycast(ray, out RaycastHit hit, rayDistance, obstacleLayer)` checks for a collider along that ray. The scene uses a maximum distance of 100 Unity units and a `LayerMask` set to the `Obstacle` layer.
4. On a hit, `RaycastHit` provides the collider through `hit.collider`. The controller looks for `ObstacleController` on that collider's GameObject and calls `RemoveObstacle()` when the component is present. It logs a diagnostic message if the hit object has no such component.

`Debug.DrawRay()` draws the ray in red for two seconds so the click direction can be inspected in the Unity Scene view during Play mode.

## Script Architecture

| Component | Responsibility |
| --- | --- |
| [InputController](Assets/Scripts/InputController.cs) | Checks for a left click and forwards its screen position to the `RaycastController` assigned in the Inspector. |
| [RaycastController](Assets/Scripts/RaycastController.cs) | Creates the camera ray, applies the distance and layer filter, and checks the hit collider for an obstacle component. |
| [ObstacleController](Assets/Scripts/ObstacleController.cs) | Implements `RemoveObstacle()` by calling `Destroy(gameObject)` on its own GameObject. |

The component-based design gives each `MonoBehaviour` one role. Input supplies a screen position, the raycast resolves the target, and the target component owns its removal behavior. The ball and chute use Unity's built-in physics components.

```mermaid
flowchart LR
    Mouse["Left mouse click"] --> Input["InputController"]
    Input -->|"ShootRay(screenPosition)"| Raycast["RaycastController"]
    Raycast -->|"Physics.Raycast with Obstacle mask"| Hit["Hit collider"]
    Hit -->|"GetComponent on the hit object"| Obstacle["ObstacleController"]
    Raycast -->|"RemoveObstacle() when found"| Obstacle
    Obstacle --> Destroy["Destroy gate GameObject"]
```

## Screenshots

![The blue ball above the chute with both red gates in place](Screenshots/gatedrop1.png)

![The ball stopped behind the first gate](Screenshots/gatedrop2.png)

![Unity Scene and Game views during Play mode after the first gate was removed](Screenshots/gatedrop3.png)

![The ball on the green platform after both gates were removed](Screenshots/gatedrop4.png)

## How to Run

1. In Unity Hub, add the `Basic_Games/Gate_Drop` directory as a project. It contains `Assets`, `Packages`, and `ProjectSettings`.
2. Open the project with Unity `6000.4.8f1` and let Unity import the assets and resolve its packages.
3. In the Project window, open [SampleScene](Assets/Scenes/SampleScene.unity) under `Assets/Scenes`.
4. Enter Play mode, focus the Game view, and left-click the red gates to release the ball.

**Play Mode verification:** In Unity `6000.4.8f1`, one left-click removed each red gate. After both gates were removed, the ball rolled down the chute and reached the green platform.
