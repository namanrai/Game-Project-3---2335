using UnityEngine;

public class Thanks : MonoBehaviour
{
    public GameObject message;        // the thanks text
    public float showSeconds = 6f;

    static bool alreadyShown;         // only show it once per game

    void Start()
    {
        message.SetActive(false);

        if (ProgressTracker.levelCheck[0] && !alreadyShown)
        {
            alreadyShown = true;
            message.SetActive(true);
            Invoke(nameof(Hide), showSeconds);
        }
    }

    void Hide() { message.SetActive(false); }
}