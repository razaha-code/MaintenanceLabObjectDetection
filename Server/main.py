from fastapi import FastAPI, UploadFile, File, Form
from PIL import Image, ImageDraw, ImageFont
import io, os, json
from datetime import datetime
from ultralytics import YOLO

app = FastAPI()
model = YOLO("yolov8n.pt")

CONF_THRESHOLD = 0.05
MIN_AREA_NORM = 0.003
MIN_SIDE_PX = 12

SAVE_DIR = "runs_server"
os.makedirs(SAVE_DIR, exist_ok=True)

def safe_id(s: str) -> str:
    return "".join(c for c in s if c.isalnum() or c in ("-", "_"))[:64]

def draw_detections(img: Image.Image, detections: list) -> Image.Image:
    # ציור על עותק כדי לא להרוס מקור
    out = img.copy().convert("RGB")
    draw = ImageDraw.Draw(out)

    # Font: ננסה ברירת מחדל (ב-Windows/Linux לפעמים אין)
    try:
        font = ImageFont.load_default()
    except:
        font = None

    for d in detections:
        # bbox בפיקסלים: מרכז+גודל -> פינות
        cx = d["bbox_px_xywh"]["cx"]
        cy = d["bbox_px_xywh"]["cy"]
        w  = d["bbox_px_xywh"]["w"]
        h  = d["bbox_px_xywh"]["h"]

        x1 = cx - w / 2
        y1 = cy - h / 2
        x2 = cx + w / 2
        y2 = cy + h / 2

        label = d["label"]
        conf = d["confidence"]
        text = f"{label} {conf:.2f}"

        # rectangle
        draw.rectangle([x1, y1, x2, y2], outline=(0, 255, 0), width=3)

        # text background
        tw, th = draw.textbbox((0, 0), text, font=font)[2:]
        draw.rectangle([x1, max(0, y1 - th - 4), x1 + tw + 6, y1], fill=(0, 255, 0))
        draw.text((x1 + 3, max(0, y1 - th - 2)), text, fill=(0, 0, 0), font=font)

    return out

@app.post("/detect")
async def detect_object(
    file: UploadFile = File(...),
    request_id: str | None = Form(default=None)
):
    contents = await file.read()
    image = Image.open(io.BytesIO(contents)).convert("RGB")
    img_width, img_height = image.size

    results = model(image)

    detections = []
    for result in results:
        boxes = result.boxes
        if boxes is None:
            continue

        for box in boxes:
            conf = float(box.conf[0].item())
            if conf < CONF_THRESHOLD:
                continue

            cx, cy, w, h = box.xywh[0].tolist()

            # סינון bbox קטן בפיקסלים
            # if w < MIN_SIDE_PX or h < MIN_SIDE_PX:
            #     continue

            cx_n = cx / img_width
            cy_n = cy / img_height
            w_n  = w  / img_width
            h_n  = h  / img_height

            # סינון לפי שטח נורמליזציה
            # if (w_n * h_n) < MIN_AREA_NORM:
            #     continue

            cls_id = int(box.cls[0].item())
            label = model.names.get(cls_id, str(cls_id))

            detections.append({
                "label": label,
                "class_id": cls_id,
                "confidence": conf,
                "bbox_norm_xywh": {"cx": cx_n, "cy": cy_n, "w": w_n, "h": h_n},
                "bbox_px_xywh":   {"cx": cx,   "cy": cy,   "w": w,   "h": h},
            })

    response = {
        "request_id": request_id,
        "image": {"width": img_width, "height": img_height},
        "conf_threshold": CONF_THRESHOLD,
        "min_area_norm": MIN_AREA_NORM,
        "min_side_px": MIN_SIDE_PX,
        "detections": detections
    }

    # ---------- שמירה לדיסק ----------
    ts = datetime.now().strftime("%Y%m%d_%H%M%S_%f")
    rid = safe_id(request_id) if request_id else "noid"
    base = f"{ts}_{rid}"

    orig_path = os.path.join(SAVE_DIR, f"{base}_orig.jpg")
    anno_path = os.path.join(SAVE_DIR, f"{base}_anno.jpg")
    json_path = os.path.join(SAVE_DIR, f"{base}.json")

    # שומר מקור
    image.save(orig_path, quality=95)

    # שומר annotated
    annotated = draw_detections(image, detections)
    annotated.save(anno_path, quality=95)

    # שומר json
    with open(json_path, "w", encoding="utf-8") as f:
        json.dump(response, f, ensure_ascii=False, indent=2)

    print(f"[Saved] {orig_path}")
    print(f"[Saved] {anno_path}")
    print(f"[Saved] {json_path}")
    # ----------------------------------

    return response
# תיקון 2: הוספת ה-Route החסר
@app.post("/upload_mesh")
async def upload_mesh(file: UploadFile = File(...)):
    contents = await file.read()
    filename = "room_scan.obj"
    with open(filename, "wb") as f:
        f.write(contents)
        
    print(f"Saved mesh to {filename} ({len(contents)} bytes)")
    return {"status": "success", "filename": filename}


# @app.post("/scene")
# async def scene(
#     scene_raw: UploadFile = File(None),
#     #scene_meta: str = Form(None),
#     scene_image: UploadFile = File(None),
# ):
#     if scene_raw:
#         raw_bytes = await scene_raw.read()
#         print("Raw scene bytes:", len(raw_bytes))
#     if scene_meta:
#         print("Meta:", scene_meta[:200])
#     if scene_image:
#         img_bytes = await scene_image.read()
#         print("Image bytes:", len(img_bytes))

#     return {"ok": True}