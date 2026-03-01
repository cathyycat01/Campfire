using UnityEngine;
using UnityEngine.Events;

public class OnTouch : MonoBehaviour
{
    public string targetName;
    public UnityEvent onTouch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
         Debug.Log(collision.name);
        Debug.Log(targetName);
        if(collision.name == targetName)
        {
            collision.gameObject.SetActive(false);
            onTouch.Invoke();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}


