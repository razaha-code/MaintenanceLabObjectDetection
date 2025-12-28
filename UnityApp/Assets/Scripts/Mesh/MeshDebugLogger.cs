using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARMeshManager))]
public class MeshDebugLogger : MonoBehaviour
{
    private ARMeshManager meshManager;

    void Awake()
    {
        meshManager = GetComponent<ARMeshManager>();
        meshManager.meshesChanged += OnMeshesChanged;
    }

    private void OnMeshesChanged(ARMeshesChangedEventArgs args)
    {
        Debug.Log($"[MeshDebug] Added: {args.added.Count}, Updated: {args.updated.Count}, Removed: {args.removed.Count}");
    }
}
