using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private int timeIsDead = 5;
    //[SerializeField] private GameObject go;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);
        DestroyObject();
    }
    void DestroyObject()
    {
        // timeIsDead = Le temps qu'il faut pour que le gameObject meurt.
        Destroy(gameObject, timeIsDead);
    }
}
