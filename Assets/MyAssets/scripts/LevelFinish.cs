using UnityEngine;

public class LevelFinish : MonoBehaviour
{
    public int index;   // 0 = level 1
    public Color offline = new Color(0.9f, 0.2f, 0.2f);
    public Color online = new Color(0.3f, 0.9f, 0.5f);

    SpriteRenderer renderer;

    void Awake() { renderer = GetComponent<SpriteRenderer>(); }

    void Start()
    {
        renderer.color = ProgressTracker.levelCheck[index] ? online : offline;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        ProgressTracker.levelCheck[index] = true;
        renderer.color = online;
    }
}