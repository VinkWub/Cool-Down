using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawPoint : MonoBehaviour
{
    public Transform player;
    public Transform spaw;
    // Start is called before the first frame update
    void Start()
    {
        player.position = spaw.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
