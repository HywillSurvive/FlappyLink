using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    [SerializeField] private float saut = 50f;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            
            rb.linearVelocity = new Vector3(0f, saut, 0f) * Time.deltaTime;
            //new Vector3(0f, saut, 0f);
            //transform.position += Vector3.up * saut * Time.deltaTime;
        }

    }
}
