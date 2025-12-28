using UnityEngine;

public class YoloProjector : MonoBehaviour
{
    [SerializeField] private BoundingBoxSpawner spawner; // 🔴 לגרור
    [SerializeField] private LayerMask worldMask;        // 🔴 WorldMesh
    [SerializeField] private float maxDistance = 15f;
    [SerializeField] private float sphereRadius = 0.03f;

    [System.Serializable]
    public struct CaptureContext
    {
        public int width, height;
        public Matrix4x4 cameraToWorld;
        public Matrix4x4 projection;
    }

    public void ProjectAll(YoloResponse resp, CaptureContext ctx)
    {
        if (resp == null || resp.detections == null) return;

        //spawner.ClearAll();

        foreach (var d in resp.detections)
        {
            Ray ray = RayFromBBoxCenter(d.bbox_norm_xywh, ctx);

            if (Physics.SphereCast(ray, sphereRadius, out RaycastHit hit, maxDistance, worldMask))
            {
                string name = $"BBox_{d.label}_{d.confidence:0.00}";
                spawner.SpawnAt(hit.point + hit.normal * 0.01f, hit.normal, name);
            }
        }
    }

    private Ray RayFromBBoxCenter(BBoxNorm bbox, CaptureContext ctx)
    {
        float u = bbox.cx;
        float v = bbox.cy;

        float ndcX = (u * 2f) - 1f;
        float ndcY = 1f - (v * 2f);

        Matrix4x4 invProj = ctx.projection.inverse;
        Vector4 clip = new Vector4(ndcX, ndcY, 1f, 1f);
        Vector4 view = invProj * clip;
        view /= view.w;

        Vector3 dirView = new Vector3(view.x, view.y, view.z).normalized;
        Vector3 originWorld = ctx.cameraToWorld.MultiplyPoint(Vector3.zero);
        Vector3 dirWorld = ctx.cameraToWorld.MultiplyVector(dirView).normalized;

        return new Ray(originWorld, dirWorld);
    }
}
