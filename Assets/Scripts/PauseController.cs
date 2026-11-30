using UnityEngine;

public class PauseController : MonoBehaviour
{
    public static bool Pause { get; private set; }  = false;
    public static void SetPause(bool isPause)
    {
        Pause = isPause;
    }
}
