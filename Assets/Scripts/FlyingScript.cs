using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    [SerializeField] private float saut = 50f;
    private Rigidbody2D rb;
    private GameObject Link;
    [SerializeField] private GameManagerScript gameManagerScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            
            rb.linearVelocity = new Vector3(0f, saut, 0f) * Time.deltaTime;
            //new Vector3(0f, saut, 0f);
            //transform.position += Vector3.up * saut * Time.deltaTime;
        }
    }
    private void OnCollisionEnter2D(Collision2D colliderInfo)
    {
        gameManagerScript.EndGame();
    }
}
