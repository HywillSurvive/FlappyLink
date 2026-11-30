using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private int timeIsDead = 15;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);
        DestroyObjectDelayed();
    }
    void DestroyObjectDelayed()
    {
        // Le temps qu'il faut pour que le gameObject meurt.
        Destroy(gameObject, timeIsDead);
    }
}
