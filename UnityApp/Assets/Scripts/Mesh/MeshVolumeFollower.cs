using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MeshVolumeFollower : MonoBehaviour
{
    [SerializeField] ARMeshManager meshManager;
    [SerializeField] Transform follow;                // Main Camera
    [SerializeField] Vector3 extents = new(6f, 3f, 6f);
    [SerializeField] float interval = 1f;

    float t;

    void Update()
    {
        if (meshManager?.subsystem == null || follow == null) return;

        t += Time.deltaTime;
        if (t < interval) return;
        t = 0f;

        meshManager.subsystem.SetBoundingVolume(follow.position, extents);
    }
}
