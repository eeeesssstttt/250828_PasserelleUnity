using UnityEngine;

[System.Serializable] //so Unity knows it is safe to use and display in component.
public struct MonsterData
{
    public string name;
    public int hp;
    public int speed;
}

public class MonsterManager : MonoBehaviour
{
    public MonsterData[] monsterData;

    void Start()
    {

    }

    void Update()
    {

    }
}
