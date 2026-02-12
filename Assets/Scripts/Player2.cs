using UnityEngine;
using UnityEngine.InputSystem;

public class Player2 : MonoBehaviour
{
    public float speed;
    public Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();  
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.upArrowKey.isPressed){
            rb.linearVelocity = new Vector3(0, 0, speed);
        }else if(Keyboard.current.downArrowKey.isPressed){
            rb.linearVelocity = new Vector3(0, 0, -speed);
        }else{
            rb.linearVelocity = Vector3.zero;
        }
    }
 }

