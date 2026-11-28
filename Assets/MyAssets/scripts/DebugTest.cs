using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DebugProgress : MonoBehaviour
{
    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (k.digit1Key.wasPressedThisFrame) ProgressTracker.levelCheck[0] = true;
        if (k.digit2Key.wasPressedThisFrame) ProgressTracker.levelCheck[1] = true;
        if (k.digit3Key.wasPressedThisFrame) ProgressTracker.levelCheck[2] = true;
        if (k.digit0Key.wasPressedThisFrame)
        {
            ProgressTracker.ResetAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}