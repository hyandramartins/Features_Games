using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Jumpscare : MonoBehaviour
{
    public Sprite []img;
    public float time;

    public void Setup(float time, Sprite []image)
    {
        Image jumpscareImage = gameObject.GetComponentInChildren<Image>();

        if(jumpscareImage != null)
        {
            int randIndex = Random.Range(0, img.Length);
            jumpscareImage.sprite = image[randIndex];
        }
        StartCoroutine(JumpscareTime(time));
    }

    public IEnumerator JumpscareTime(float time)
    {
        PauseController.SetPause(true);
        yield return new WaitForSeconds(time);
        PauseController.SetPause(false);
        Destroy(gameObject);
    }
}
