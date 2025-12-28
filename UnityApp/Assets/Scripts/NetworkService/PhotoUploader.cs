using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class PhotoUploader : MonoBehaviour
{
    [SerializeField]
    private string uploadUrl = "http://127.0.0.1:8000/detect";
    [SerializeField] private YoloCoordinator coordinator; 
    [SerializeField]
    private string fileFieldName = "file";

    public void Upload(byte[] imageBytes, string localFilePath)
    {
        if (imageBytes == null || imageBytes.Length == 0)
        {
            Debug.LogError("[PhotoUploader] imageBytes is null or empty, nothing to upload.");
            return;
        }

        Debug.Log($"[PhotoUploader] Starting upload. Bytes: {imageBytes.Length}, local path: {localFilePath}");
        StartCoroutine(UploadCoroutine(imageBytes));
    }

    private IEnumerator UploadCoroutine(byte[] imageBytes)
    {
        WWWForm form = new WWWForm();
        form.AddBinaryData(fileFieldName, imageBytes, "hololens_photo.jpg", "image/jpeg");

        using (UnityWebRequest www = UnityWebRequest.Post(uploadUrl, form))
        {
            Debug.Log("[PhotoUploader] Sending POST request to " + uploadUrl);
            yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (www.result != UnityWebRequest.Result.Success)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                Debug.LogError("[PhotoUploader] Upload failed: " + www.error);

                if (www.downloadHandler != null && !string.IsNullOrEmpty(www.downloadHandler.text))
                {
                    Debug.LogError("[PhotoUploader] Server response: " + www.downloadHandler.text);
                }
            }
            else
            {
                Debug.Log("[PhotoUploader] Upload success.");
                if (www.downloadHandler != null)
                {
                    coordinator.OnYoloResponse(www.downloadHandler.text);
                    Debug.Log("[PhotoUploader] Server response: " + www.downloadHandler.text);
                }
            }
        }
    }
}
