using UnityEngine;

public class StaticExample : MonoBehaviour
{
    public static string staticVar;
    public string normalVar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        staticVar = normalVar;
    }

    // Update is called once per frame
    public static void PrintStaticVar()
    {
        Debug.Log(staticVar);
    }
}
