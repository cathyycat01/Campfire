using UnityEngine;

public class Jalan : MonoBehaviour
{
    public float speed;
    public Vector2 direction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnLeft()
    {
        direction = Vector2.left;
    }
    public void OnRight()
    {
        direction = Vector2.right;
    }
    public void OnUp()
    {
        direction = Vector2.up;
    }
    public void OnDown()
    {
        direction = Vector2.down;
    }

    public void OnKeyMoveUp()
    {
        direction = Vector2.zero;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }
}
