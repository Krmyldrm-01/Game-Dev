using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    // RaycastController scriptinin referansını alıyoruz.
    [SerializeField] private RaycastController raycastController;

    private void Update()
    {
        // Fare cihazı mevcut mu?
        if (Mouse.current == null) return;

        // Farenin sol tuşuna basıldı mı?
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Farenin ekran koordinatlarını alıyoruz.
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            raycastController.ShootRay(mousePosition);
        }
    }
}