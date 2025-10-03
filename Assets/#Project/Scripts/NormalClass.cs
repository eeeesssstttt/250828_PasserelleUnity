using UnityEngine;

public class NormalClass
{
    public int number = 3;
    public string text = "Hi Mom.";
    public int test;

    public NormalClass()
    {
        test = 12;
    }
    public NormalClass(int number, string text)
    {
        this.number = number;
        this.text = text;
    }
}
