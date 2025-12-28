using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class SceneUploader : MonoBehaviour
{
    [SerializeField]
    private string uploadUrl = "http://127.0.0.1:8000/scene"; // אנדפוינט חדש

    public void UploadScene(byte[] rawSceneBytes, string metaJson, byte[] screenshotBytes)
    {
        StartCoroutine(UploadSceneCoroutine(rawSceneBytes, metaJson, screenshotBytes));
    }

    private IEnumerator UploadSceneCoroutine(byte[] rawSceneBytes, string metaJson, byte[] screenshotBytes)
    {
        WWWForm form = new WWWForm();

        if (rawSceneBytes != null && rawSceneBytes.Length > 0)
        {
            form.AddBinaryData("scene_raw", rawSceneBytes, "scene.su", "application/octet-stream");
        }

        if (!string.IsNullOrEmpty(metaJson))
        {
            form.AddField("scene_meta", metaJson);
        }

        if (screenshotBytes != null && screenshotBytes.Length > 0)
        {
            form.AddBinaryData("scene_image", screenshotBytes, "scene.jpg", "image/jpeg");
        }

        using (UnityWebRequest www = UnityWebRequest.Post(uploadUrl, form))
        {
            Debug.Log("[SceneUploader] Sending scene POST...");
            yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (www.result != UnityWebRequest.Result.Success)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                Debug.LogError("[SceneUploader] Upload failed: " + www.error);
                if (www.downloadHandler != null)
                    Debug.LogError("[SceneUploader] Server response: " + www.downloadHandler.text);
            }
            else
            {
                Debug.Log("[SceneUploader] Upload success: " + www.downloadHandler.text);
            }
        }
    }
}
