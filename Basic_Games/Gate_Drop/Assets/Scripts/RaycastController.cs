using UnityEngine;

public class RaycastController : MonoBehaviour
{
    // Işını göndereceğimiz kamera.
    [SerializeField] private Camera mainCamera;

    // Algılanacak nesnelerin Layer bilgisi.
    [SerializeField] private LayerMask obstacleLayer;

    // Işının maksimum mesafesi.
    [SerializeField] private float rayDistance = 100f;


    public void ShootRay(Vector2 mousePosition)
    {

        /*
        Yapı	Görevi
        Ray	              ==>   Işının başlangıç noktasını ve yönünü tutar.
        RaycastHit        ==>	Işının çarptığı nesnenin bilgilerini tutar.
        Physics.Raycast() ==>	Işın boyunca çarpışma kontrolü gerçekleştirir.
        */
        // Ekran koordinatından 3D dünyaya doğru ışın oluşturuyoruz.
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        // Işını Scene View üzerinde çiziyoruz.
        Debug.DrawRay(ray.origin, ray.direction * rayDistance,
                      Color.red, 2f);

        if (Physics.Raycast(ray, out RaycastHit hit,
                     rayDistance, obstacleLayer))
        {
            // Çarpılan nesnenin ObstacleController bileşenini alıyoruz.
            ObstacleController obstacle =
                hit.collider.GetComponent<ObstacleController>();

            // Bileşen mevcutsa engeli kaldırıyoruz.
            if (obstacle != null)
            {
                obstacle.RemoveObstacle();
            }
            else
            {
                Debug.Log("ObstacleController component not found on the hit object.");
            }
        }
    }
}