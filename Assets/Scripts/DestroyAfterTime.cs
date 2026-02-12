using UnityEngine;

public class Destroy : MonoBehaviour
{
    public float destroyTime = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, destroyTime);
    }

}
