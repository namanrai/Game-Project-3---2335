using UnityEngine;

public class DoorFreeze : MonoBehaviour
{
    public string parameterName = "SwitchFlipped";
    public float freezeAfter = 1.0f;   // freezing animation after door opens

    Animator anim;
    Collider2D blocker;
    bool opened;

    void Awake(){
        anim = GetComponentInChildren<Animator>();
        blocker = GetComponentInChildren<Collider2D>();
    }

    public void Open(){
        if (opened) return;
        opened = true;
        anim.SetTrigger(parameterName);
        blocker.enabled = false;
        Invoke(nameof(Freeze), freezeAfter);
    }

    void Freeze() { anim.speed = 0f; }
}