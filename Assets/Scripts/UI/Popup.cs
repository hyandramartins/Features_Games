using TMPro;
using UnityEngine;

public class Popup : MonoBehaviour
{
    public TMP_Text popupText;

    public void Setup(float time, string text)
    {
        popupText.text = text;
        Destroy(gameObject, time);
    }
}
