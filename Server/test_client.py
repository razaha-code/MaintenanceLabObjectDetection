import requests
from PIL import Image
import io
import _json

# 1. יצירת "סתם תמונה" (ריבוע אדום 100x100) בזיכרון
# הערה: YOLO כנראה לא ימצא כאן כלום, אבל זה בודק שהשרת מגיב
filename = "object.jpeg" 

# 2. שליחת התמונה לשרת

print(f"Reading file '{filename}' and sending to server...")

# 2. שליחת התמונה לשרת
# שינוי קריטי: הנתיב בשרת החדש הוא /detect
url = "http://127.0.0.1:8000/detect"

try:
    # 1. פתיחת קובץ תמונה אמיתי מהמחשב (במקום לייצר ריבוע אדום)
    with open(filename, "rb") as f:
        img_byte_arr = f.read()

    # שליחת בקשת POST
    response = requests.post(url, files={"file": (filename, img_byte_arr, "image/jpeg")})
    
    # 3. הדפסת התשובה
    if response.status_code == 200:
        data = response.json()
        print(data)
        print("\n--- Server Response ---")
        #print(_json.dumps(data, ensure_ascii=False, indent=2))

        
        if data.get("found"):
            print(f"SUCCESS! The server saw: {data['label']}")
            print(f"Confidence: {data['confidence']}")
            print(f"Coordinates: {data['normalized_coords']}")
        else:
            print("Server responded, but found nothing (Try a clearer image).")
            
    else:
        print("Client: Failed.", response.text)

except FileNotFoundError:
    print(f"Error: Could not find the file '{filename}'. Make sure you put a real image in the folder!")
except Exception as e:
    print(f"Client Error: {e}")