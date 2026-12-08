using UnityEngine;

public class CameraAdjust : MonoBehaviour
{
    void Awake()
    {
        if (Camera.main.aspect * 16f < 9f)
        {
            float newAspect = 9 - Camera.main.aspect * 16f;
            Camera.main.fieldOfView = 60f + (2 * newAspect - newAspect) * 5;
        }
    }
}
