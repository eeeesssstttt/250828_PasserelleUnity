using System.Collections;
using UnityEngine;

public class FollowPath : MonoBehaviour
{
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private float travelTime;

    private float startTime;
    private bool coroutineRunning;

    IEnumerator MoveBetweenPoints()
    {
        coroutineRunning = true;
        startTime = Time.time;
        transform.position = startPoint.position;
        float t;

        while (Time.time - startTime < travelTime)
        {
            t = (Time.time - startTime) / travelTime;
            transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);
            yield return true;
        }

        transform.position = endPoint.position;
        coroutineRunning = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(MoveBetweenPoints());
        // wrapper autour de méthode en cours 
    }

    // Update is called once per frame
    void Update()
    {
        // t = (Time.time - startTime) / travelTime;
        // // = temps écoulé / temps total
        // transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);

        // if (transform.position == endPoint.position)
        // {
        //     Transform temp = endPoint;
        //     endPoint = startPoint;
        //     startPoint = temp;
        //     startTime = Time.time;
        // }

        if (!coroutineRunning) //means it is no longer running.
        {
            Transform temp = startPoint;
            startPoint = endPoint;
            endPoint = temp;
            StartCoroutine(MoveBetweenPoints());
        }
    }
}
