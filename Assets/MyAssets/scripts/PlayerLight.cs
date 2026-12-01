using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLight : MonoBehaviour
{
    public GameObject ChestLight;   // Ellen's ChestLight object

    void Start(){
        ChestLight.SetActive(false);   
    }

    void Update(){
        if (!ProgressTracker.hasFlashlight) return;   // locked until picked up
        if (Keyboard.current == null) return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
            ChestLight.SetActive(!ChestLight.activeSelf);
    }
}