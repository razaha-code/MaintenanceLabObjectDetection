using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Microsoft.MixedReality.SceneUnderstanding;

public class SceneCaptureManager : MonoBehaviour
{
    [SerializeField] private SceneUploader uploader;
    // אם תרצה אחר כך גם צילום תמונה:
    // [SerializeField] private PhotoCaptureManager photoCapture;

    // פונקציה שהכפתור שלך יקרא אליה
    public void CaptureScene()
    {
        // מריץ את ה־Task בלי לחסום את Unity
        _ = CaptureSceneAsync();
    }

    private async Task CaptureSceneAsync()
    {
        // 1. בקשת גישה ל-Scene Understanding
        var access = await SceneObserver.RequestAccessAsync();
        if (access != SceneObserverAccessStatus.Allowed)
        {
            Debug.LogError("[SceneCapture] SceneObserver access = " + access);
            return;
        }

        // 2. הגדרות שאילתא
        var settings = new SceneQuerySettings
        {
            EnableSceneObjectQuads = true,
            EnableSceneObjectMeshes = true,
            EnableWorldMesh = true,
            EnableOnlyObservedSceneObjects = false,
            RequestedMeshLevelOfDetail = SceneMeshLevelOfDetail.Fine
        };

        float radius = 5.0f; // מטרים סביב המשתמש

        // 3. מחשבים סצנה סריאליזיבית (בינארית)
        SceneBuffer buffer = await SceneObserver.ComputeSerializedAsync(settings, radius);

        // 4. מוציאים את ה-byte[]
        byte[] rawSceneBytes = new byte[buffer.Size];
        buffer.GetData(rawSceneBytes);

        // 5. אם רוצים לעבוד עם האובייקטים – עושים Deserialize
        Scene scene = Scene.Deserialize(rawSceneBytes);

        // 6. בונים meta JSON פשוט על האובייקטים
        string metaJson = BuildSceneMetadataJson(scene);

        // 7. (אופציונלי) צילום תמונה – כרגע מושבת כדי שלא יהיה שגיאות קומפילציה
        byte[] screenshotBytes = null;
        // אם תוסיף ב-PhotoCaptureManager פונקציה async שמחזירה byte[]:
        // if (photoCapture != null)
        //     screenshotBytes = await photoCapture.CapturePhotoToBytesAsync();

        // 8. שליחה לשרת
        if (uploader != null)
        {
            uploader.UploadScene(rawSceneBytes, metaJson, screenshotBytes);
        }
        else
        {
            Debug.LogWarning("[SceneCapture] Uploader is not assigned in the Inspector.");
        }
    }

    // ----- מודלים ל-JSON -----

    [System.Serializable]
    private class SceneObjectInfo
    {
        public string id;
        public string kind;
        public int meshCount;
        public int quadCount;
    }

    [System.Serializable]
    private class SceneMeta
    {
        public List<SceneObjectInfo> objects;
    }

    // בונה JSON פשוט מה-Scene
    private string BuildSceneMetadataJson(Scene scene)
    {
        var list = new List<SceneObjectInfo>();

        foreach (var so in scene.SceneObjects)
        {
            list.Add(new SceneObjectInfo
            {
                id = so.Id.ToString(),
                kind = so.Kind.ToString(),
                meshCount = so.Meshes?.Count ?? 0,
                quadCount = so.Quads?.Count ?? 0
            });
        }

        var wrapper = new SceneMeta { objects = list };
        return JsonUtility.ToJson(wrapper);
    }
}
