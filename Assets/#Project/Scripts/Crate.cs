using UnityEngine;

public class Crate : MonoBehaviour, IDestroyable
{
    public void DestroyObject()
    {
        Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
