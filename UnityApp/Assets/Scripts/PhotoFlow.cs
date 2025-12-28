#if false

using UnityEngine;
public class PhotoFlow : MonoBehaviour
{
    [SerializeField] private PhotoCaptureManager captureManager;
    [SerializeField] private PhotoUploader uploader;

    private void Awake()
    {
        captureManager.OnPhotoCaptured += uploader.Upload;
    }

    public void CaptureAndUpload()
    {
        captureManager.CapturePhoto();
    }
}
#endif
