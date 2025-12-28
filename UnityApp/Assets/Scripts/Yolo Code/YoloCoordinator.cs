using UnityEngine;

public class YoloCoordinator : MonoBehaviour
{
    [SerializeField] private YoloProjector projector; // 🔴 לגרור

    private YoloProjector.CaptureContext lastCtx;

    // 📸 נקרא מה-PhotoCaptureManager
    public void SetCaptureContext(YoloProjector.CaptureContext ctx)
    {
        lastCtx = ctx;
    }

    // 🌐 נקרא מה-NetworkService
    public void OnYoloResponse(string responseText)
    {
        YoloResponse resp = JsonUtility.FromJson<YoloResponse>(responseText);
        projector.ProjectAll(resp, lastCtx);
    }
}
