using UnityEngine;
using UnityEngine.Events;

public class OnTrampoline : MonoBehaviour
{
    public string tarName;
    public UnityEvent<Rigidbody2D> onTrampoline;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.name);
        Debug.Log(tarName);
        if(collision.name == tarName)
        {
            Rigidbody2D _rb = collision.GetComponent<Rigidbody2D>();

            if(_rb)
                onTrampoline.Invoke(_rb);
        }
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
