using UnityEngine;

public class WreckingBall : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        IDestroyable thing = other.GetComponent<IDestroyable>();
        if (thing != null)
        {
            thing.DestroyObject();
        }
    }
}
