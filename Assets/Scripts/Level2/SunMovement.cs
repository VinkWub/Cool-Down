using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SunMovement : MonoBehaviour
{
    // public Transform player;
    public Transform player;
    public Transform wayPoint;

    public bool sunStart;

    [SerializeField] float sunSpeed;
    [SerializeField] float timeDelay;

  
    void Start()
    {
        sunStart = false;
        StartCoroutine(TimeDelay());
    }

    void Update()
    {
       if(!sunStart)
        {
            return;
        }

        float newY = player.position.y;

        float newX = Mathf.MoveTowards(transform.position.x, player.position.x, sunSpeed * Time.deltaTime);

        transform.position = new Vector2(newX, newY + 2.7949999f);
    }

    IEnumerator TimeDelay()
    {
        while (Vector2.Distance(transform.position, wayPoint.position) > 0.05f)
        {
            transform.position = Vector2.MoveTowards(transform.position, wayPoint.position, sunSpeed * Time.deltaTime);
            yield return null;
        }
        
        yield return new WaitForSeconds(timeDelay);

        sunStart = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

}
