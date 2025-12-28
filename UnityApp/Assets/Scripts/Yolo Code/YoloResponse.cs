using System;
using UnityEngine;

[Serializable]
public class YoloResponse
{
    public string request_id;
    public ImageInfo image;
    public float conf_threshold;
    public float min_area_norm;
    public int min_side_px;
    public Detection[] detections;
}

[Serializable]
public class ImageInfo
{
    public int width;
    public int height;
}

[Serializable]
public class Detection
{
    public string label;
    public int class_id;
    public float confidence;
    public BBoxNorm bbox_norm_xywh;
    public BBoxPx bbox_px_xywh;
}

[Serializable]
public class BBoxNorm
{
    public float cx, cy, w, h;
}

[Serializable]
public class BBoxPx
{
    public float cx, cy, w, h;
}
