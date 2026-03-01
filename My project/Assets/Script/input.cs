using UnityEngine;
using UnityEngine.Events;

public class input : MonoBehaviour
{
    public UnityEvent OnLeft;
    public UnityEvent OnRight;
    public UnityEvent OnUp;
    public UnityEvent OnDown;
    public UnityEvent onBounce;
    public UnityEvent OnKeyMoveUp;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            OnLeft.Invoke();
        }
        if (Input.GetKey(KeyCode.D))
        {
            OnRight.Invoke();
        } 
        if (Input.GetKey(KeyCode.W))
        {
            OnUp.Invoke();
        } 
        if (Input.GetKey(KeyCode.S))
        {
            OnDown.Invoke();
        }
        if (Input.GetKey(KeyCode.Space))
        {
            onBounce.Invoke();
        }
        if (Input.GetKeyUp(KeyCode.A)||Input.GetKeyUp(KeyCode.D)||Input.GetKeyUp(KeyCode.W)||Input.GetKeyUp(KeyCode.S)||Input.GetKeyUp(KeyCode.Space))
        {
            OnKeyMoveUp.Invoke();
        }
    }
}
