using UnityEngine;
using Microsoft.MixedReality.SceneUnderstanding; 

public class MySceneObserver : MonoBehaviour
{
    void Start()
    {

        if (SceneObserver.IsSupported())
        {
            Debug.Log("Scene Understanding is supported and ready!");
        }
        else
        {
            Debug.LogError("Scene Understanding is NOT supported on this device/editor.");
        }
    }

    public async void TriggerScan()
    {
        Debug.Log("Starting scan...");
        
        var settings = new SceneQuerySettings() { EnableSceneObjectQuads = true };
        var result = await SceneObserver.ComputeAsync(settings, 5.0f);

        Debug.Log($"Scan finished! Found {result.SceneObjects.Count} objects.");
    }
}