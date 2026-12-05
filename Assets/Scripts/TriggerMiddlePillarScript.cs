using UnityEngine;

public class TriggerMiddlePillarScript : MonoBehaviour
{
    private ScoreScript score;
    void Start()
    {
        score = GameObject.FindAnyObjectByType<ScoreScript>();
    }

   
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D colliderInfo)
    {
        score.AddScore();
    }
}
