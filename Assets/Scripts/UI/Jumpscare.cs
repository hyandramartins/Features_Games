using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Jumpscare : MonoBehaviour
{
    public GameObject UIprefab;
    public Sprite []img;
    public float time;

    public void Setup(float time, Sprite []image)
    {
        GameObject jumpscare = Instantiate(UIprefab);
        Image jumpscareImage = jumpscare.GetComponentInChildren<Image>();

        if(jumpscareImage != null)
        {
            int randIndex = Random.Range(0, img.Length);
            jumpscareImage.sprite = image[randIndex];
        }
        Destroy(jumpscare, time);
    }
}
