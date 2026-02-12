using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Player2 : MonoBehaviour
{
    public float speed;
    public Rigidbody rb;

    public int flipControls = 1;
    private Vector3 originalSize;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>(); 
        originalSize = transform.localScale;   
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.upArrowKey.isPressed){
            rb.linearVelocity = new Vector3(0, 0, speed*flipControls);
        }else if(Keyboard.current.downArrowKey.isPressed){
            rb.linearVelocity = new Vector3(0, 0, -speed*flipControls);
        }else{
            rb.linearVelocity = Vector3.zero;
        }
    }

    public void ReverseControls(float duration){
        StartCoroutine(ReverseRoutine(duration));
    }

    public void Shrink(float duration, float shrinkAmount){
        StartCoroutine(ShrinkRoutine(duration, shrinkAmount));
    }

    private IEnumerator ReverseRoutine(float duration){
        flipControls = -1;
        yield return new WaitForSeconds(duration);
        flipControls = 1;
    }

    private IEnumerator ShrinkRoutine(float duration, float shrinkAmount){
        transform.localScale = new Vector3(originalSize.x, originalSize.y, originalSize.z*shrinkAmount);
        yield return new WaitForSeconds(duration);

        transform.localScale = originalSize;
    }

 }

