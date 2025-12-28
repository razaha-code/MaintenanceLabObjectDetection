using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Windows.WebCam;

public class PhotoCaptureManager : MonoBehaviour
{
    private PhotoCapture photoCaptureObject = null;
    private Resolution cameraResolution;

    [SerializeField] private YoloCoordinator coordinator; // 🔴 לגרור ב-Inspector
    [SerializeField] private PhotoUploader uploader;      // 🔴 לגרור ב-Inspector

    public void CapturePhoto()
    {
        PhotoCapture.CreateAsync(false, OnPhotoCaptureCreated);
    }

    private void OnPhotoCaptureCreated(PhotoCapture captureObject)
    {
        photoCaptureObject = captureObject;

        cameraResolution = PhotoCapture.SupportedResolutions
            .OrderByDescending(res => res.width * res.height)
            .First();

        CameraParameters c = new CameraParameters
        {
            hologramOpacity = 0.0f,
            cameraResolutionWidth = cameraResolution.width,
            cameraResolutionHeight = cameraResolution.height,
            pixelFormat = CapturePixelFormat.BGRA32
        };

        photoCaptureObject.StartPhotoModeAsync(c, OnPhotoModeStarted);
    }

    private void OnPhotoModeStarted(PhotoCapture.PhotoCaptureResult result)
    {
        if (!result.success)
        {
            Debug.LogError("[PhotoCaptureManager] Unable to start photo mode!");
            Cleanup();
            return;
        }

        photoCaptureObject.TakePhotoAsync(OnCapturedPhotoToMemory);
    }

    private void OnCapturedPhotoToMemory(PhotoCapture.PhotoCaptureResult result, PhotoCaptureFrame photoCaptureFrame)
    {
        if (!result.success)
        {
            Debug.LogError("[PhotoCaptureManager] Failed to capture photo to memory");
            StopAndCleanup();
            return;
        }

        if (!photoCaptureFrame.TryGetCameraToWorldMatrix(out Matrix4x4 cameraToWorld))
        {
            Debug.LogError("[PhotoCaptureManager] TryGetCameraToWorldMatrix failed");
            StopAndCleanup();
            return;
        }

        if (!photoCaptureFrame.TryGetProjectionMatrix(out Matrix4x4 projection))
        {
            Debug.LogError("[PhotoCaptureManager] TryGetProjectionMatrix failed");
            StopAndCleanup();
            return;
        }

        // ✅ build ctx + send to coordinator
        var ctx = new YoloProjector.CaptureContext
        {
            width = cameraResolution.width,
            height = cameraResolution.height,
            cameraToWorld = cameraToWorld,
            projection = projection
        };

        if (coordinator != null)
            coordinator.SetCaptureContext(ctx);
        else
            Debug.LogWarning("[PhotoCaptureManager] Coordinator is not assigned.");

        // ✅ copy pixels -> jpg
        Texture2D targetTexture = new Texture2D(
            cameraResolution.width,
            cameraResolution.height,
            TextureFormat.BGRA32,
            false
        );

        photoCaptureFrame.UploadImageDataToTexture(targetTexture);
        byte[] imageBytes = targetTexture.EncodeToJPG();

        // (אופציונלי) שמירה לדיסק
        string filename = $"CapturedImage_{Time.time}.jpg";
        string filePath = Path.Combine(Application.persistentDataPath, filename);
        File.WriteAllBytes(filePath, imageBytes);
        Debug.Log($"[PhotoCaptureManager] Saved photo to: {filePath}, bytes: {imageBytes.Length}");

        // ✅ upload
        if (uploader != null)
            uploader.Upload(imageBytes, filePath);
        else
            Debug.LogWarning("[PhotoCaptureManager] Uploader is not assigned.");

        StopAndCleanup();
    }

    private void StopAndCleanup()
    {
        if (photoCaptureObject != null)
            photoCaptureObject.StopPhotoModeAsync(OnStoppedPhotoMode);
        else
            Cleanup();
    }

    private void OnStoppedPhotoMode(PhotoCapture.PhotoCaptureResult result)
    {
        Cleanup();
    }

    private void Cleanup()
    {
        if (photoCaptureObject != null)
        {
            photoCaptureObject.Dispose();
            photoCaptureObject = null;
        }
        Debug.Log("[PhotoCaptureManager] Photo mode stopped and resources cleaned up.");
    }
}
