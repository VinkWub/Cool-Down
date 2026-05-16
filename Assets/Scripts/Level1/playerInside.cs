using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerInside : MonoBehaviour
{
    public Transform player;
    public Transform inSide;
    
    public bool isInside = false;
 
    void Update()
    {
        // ถ้า Player อยู่ใน Trigger และกด F ให้ย้ายตำแหน่ง Player ไปในตำแหน่ง Inside
        if(isInside && Input.GetKeyDown(KeyCode.F))
        {
            player.position = inSide.position;
        }
    }

    // ฟังก์ชันตรวจจับการชนของ Player กับ GameObject ที่เป็น Trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            isInside = true;
        }
    }

    // ฟังก์ชันตรวจจับ Player เมื่อไม่ชน GameObject
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            isInside = false;
        }
    }
}
