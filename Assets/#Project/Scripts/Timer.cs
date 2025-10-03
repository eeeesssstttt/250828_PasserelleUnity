using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{

    [SerializeField] private float delay;
    private float otherTimer;

    void Start()
    {
        otherTimer = Time.time;
        StartCoroutine(TimerCoroutine());
        StartCoroutine(Disco());
    }

    // Update is called once per frame
    void Update()
    {
        if (delay > 0f)
        {
            delay -= Time.deltaTime;
            if (delay <= 0f)
            {
                ColorChange(Color.red);
            }
        }

        // if (Time.time - otherTimer > delay)
        // {
        //     ColorChange(new Color(0,1,1));
        // }
    }

    IEnumerator TimerCoroutine()
    {
        yield return new WaitForSeconds(delay * 2);
        ColorChange(Color.cyan);
        yield return new WaitForSeconds(2);
        ColorChange(Color.yellow);
    }

    IEnumerator Disco()
    {
        while (true)
        {
            ColorChange(Random.ColorHSV());
            yield return true;
        }
    }

    void ColorChange(Color color)
    {
        Renderer renderer = GetComponent<Renderer>();
        renderer.material.color = color;
    }
}
