using UnityEngine;

public class DoorUnlock : MonoBehaviour{
    public int level;               // 0 = door to level 1, 1 = level 2, 2 = level 3
    public string parameterName = "SwitchFlipped"; //animation trigger
    public float freezeAfter = 1.0f; //to freeze the door animation

    Animator anim;
    bool opened;

    void Awake() { anim = GetComponent<Animator>(); }

    bool IsUnlocked(){
        if (level == 0) return true;
        return ProgressTracker.levelCheck[level - 1];
    }

    void Update(){
        if (opened || !IsUnlocked()) return;
        opened = true;
        anim.SetTrigger(parameterName);
        GetComponentInChildren<Collider2D>().enabled = false;
        Invoke(nameof(Freezer), freezeAfter);
    }
       void Freezer()
    {
        anim.speed = 0f;
    }
}