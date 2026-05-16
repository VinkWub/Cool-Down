using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartTime : MonoBehaviour
{
    [SerializeField] float start321;
    [SerializeField] float waitTime;
    public GameObject is321;

    void Start()
    {
        is321.SetActive(false);
        StartCoroutine(startDelay());
    }
    
    // ฟังก์ชันหน่วงเวลานับ 3 2 1 ก่อนเริ่มเกม
    IEnumerator startDelay()
    {
        yield return new WaitForSeconds(start321);
        is321.SetActive(true);
        yield return new WaitForSeconds(waitTime);
        is321.SetActive(false);
    }
}
