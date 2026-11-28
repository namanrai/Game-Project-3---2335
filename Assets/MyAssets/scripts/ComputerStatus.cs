using UnityEngine;

public class ComputerStatus : MonoBehaviour{
    public int level;      // 0 = level 1, 1 = level 2, 2 = level 3
    public bool forceDone;      //test
    public Color offline = new Color(0.7f, 0.2f, 0.2f);
    public Color online = new Color(0.4f, 0.9f, 0.5f);

    SpriteRenderer render;

    void Awake() { render = GetComponent<SpriteRenderer>(); }

    void Start()
    {
        Debug.Log(name + " has level index " + level);
    }

    void Update(){
        bool done = forceDone || ProgressTracker.levelCheck[level];
        render.color = Color.Lerp(render.color, done ? online : offline, Time.deltaTime * 5f);
    }
}