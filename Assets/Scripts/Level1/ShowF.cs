using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowF : MonoBehaviour
{
    public GameObject TextF;
    void Start()
    {
        // โชว์ข้อความตัว F
        TextF.SetActive(false);
    }

    // ฟังก์ชันตรวจจับการชนของ Player กับ GameObject ที่เป็น Trigger
    void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.CompareTag("Player"))
        {
            TextF.SetActive(true);
        }
    }

    // ฟังก์ชันตรวจจับ Player เมื่อไม่ชน GameObject
    void OnTriggerExit2D(Collider2D other) 
    {
        if (other.CompareTag("Player"))
        {
            TextF.SetActive(false);
        }
        
    }
}
