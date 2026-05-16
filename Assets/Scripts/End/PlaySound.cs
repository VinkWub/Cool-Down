using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip Sound1;
    [SerializeField] private AudioClip Sound2;
    [SerializeField] private float playTime1;
    [SerializeField] private float playTime2;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(play());
    }
    void Update()
    {
        
    }

    //ฟังก์ชันเล่นเสียงเอฟเฟคในคัตซีนสุดทาย
    IEnumerator play()
    {
        yield return new WaitForSeconds(playTime1);
        audioSource.PlayOneShot(Sound1);
        yield return new WaitForSeconds(playTime2);
        audioSource.PlayOneShot(Sound2);
    }
}
