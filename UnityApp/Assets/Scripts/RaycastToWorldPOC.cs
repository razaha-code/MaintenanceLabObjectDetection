using UnityEngine;

public class RaycastToWorldPOC : MonoBehaviour
{
    [SerializeField] private Transform rayOrigin;   // Main Camera
    [SerializeField] private float maxDistance = 15f;
    [SerializeField] private GameObject hitMarkerPrefab;
    private float timer = 0f;
    private float intervalSeconds = 5f;
    private GameObject lastMarker;
    public void Update()
    {
        timer += Time.deltaTime;
        if(timer >= intervalSeconds)
        {
            timer = 0f;
            Cast();
        }

    }

    public void Cast()
    {
        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            Debug.Log($"[RayPOC] HIT {hit.collider.name} at {hit.point}");
            Debug.Log($"HIT name={hit.collider.name}, layer={LayerMask.LayerToName(hit.collider.gameObject.layer)}");
            Debug.Log(
    $"HIT {hit.collider.name} | " +
    $"WorldPoint={hit.point} | " +
    $"Depth={hit.distance:F2}m"
);


            if (hitMarkerPrefab != null)
            {
                if (lastMarker != null) Destroy(lastMarker);
                lastMarker = Instantiate(hitMarkerPrefab, hit.point, Quaternion.identity);
            }
        }
        else
        {
            Debug.Log("[RayPOC] MISS");
        }
    }
}
