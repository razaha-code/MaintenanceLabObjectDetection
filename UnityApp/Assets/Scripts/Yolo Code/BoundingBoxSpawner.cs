using UnityEngine;

public class BoundingBoxSpawner : MonoBehaviour
{
    [SerializeField] private GameObject boxPrefab;   // 🔴 לגרור Prefab
    [SerializeField] private Transform boxesParent;  // 🔴 Empty GO בשם "Detections"
    [SerializeField] private float defaultSize = 0.25f;

  

    public void SpawnAt(Vector3 pos, Vector3 normal, string label)
    {
        var go = Instantiate(boxPrefab, pos, Quaternion.LookRotation(normal), boxesParent);
        go.name = label;

        var dl = go.GetComponentInChildren<DetectionLabel>();
        if (dl != null) dl.SetText(label);
    }


    public void ClearAll()
    {
        foreach (Transform t in boxesParent)
            Destroy(t.gameObject);
    }
}
