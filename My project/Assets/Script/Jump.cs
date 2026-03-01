using UnityEngine;

public class Jump : MonoBehaviour
{
    public float bounceForce;
    public Vector2 direction;
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void OnBounce()
    {
        rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
    }
    
    
    

    // Update is called once per frame
    void Update()
    {
        //transform.position += (Vector3)(direction * bounceForce * Time.deltaTime);
        
    }
}
