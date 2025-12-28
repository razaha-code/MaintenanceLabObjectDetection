using UnityEngine;
using TMPro;

public class DetectionLabel : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    public void SetText(string s)
    {
        if (text != null) text.text = s;
    }
}
