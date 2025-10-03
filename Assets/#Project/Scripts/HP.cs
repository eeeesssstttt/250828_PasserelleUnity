using UnityEngine;

public class HP : MonoBehaviour
{
    [SerializeField] int maxHP = 10; //private
    [HideInInspector] public int currentHP; //private with get-set or public. 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHP = maxHP;
    }

    void ResetHP()
    {
        currentHP = maxHP;
    }

    public void Heal(int amount)
    {
        currentHP = Mathf.Min(currentHP + amount, maxHP);
    }

    public void LevelUp()
    {
        maxHP += 5;
        ResetHP();
    }
}
