using UnityEngine;


public class RotatoPotato : MonoBehaviour
{
    public Transform potato;
    public NormalClass normal = new NormalClass();
    public int test;

    public RotatoPotato()
    {
        test = 42;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // potato = GameObject.FindAnyObjectByType<BoxCollider>().transform;
        Debug.Log(normal.text);
        test = 42;
    }

    // Update is called once per frame
    void Update()
    {
        potato.Rotate(0, 360 * Time.deltaTime, 0);
    }
}
