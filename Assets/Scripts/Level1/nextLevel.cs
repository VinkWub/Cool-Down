using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class nextLevel : MonoBehaviour
{
    public List<humanSystem> Humans = new List<humanSystem>();
    private Dictionary<humanSystem, bool> lastPhase = new Dictionary<humanSystem, bool>();

    public int numberOfHumans;
    public int point;

    [SerializeField] public float delay;

    void Start()
    {
        Humans = new List<humanSystem>(FindObjectsOfType<humanSystem>());
        numberOfHumans = Humans.Count;

        // เก็บจำนวนของ NPC ทั้งหมด
        foreach (var h in Humans)
        {
            lastPhase[h] = h.isPhase2;
        }
    }

    void Update()
    {
        CountPoint();
        NextScene();
    }

    // ฟังก์ชันเช็กว่าผ่านด่านแล้วหรือยัง
    void NextScene()
    {
        // ถ้าให้น้ำผลไม้จน NPC ทุกตัวสดชื่น ให้หน่วงเวลาแล้วเปลี่ยนเป็นซีนถัดไป
        if(point == numberOfHumans)
        {
            StartCoroutine(NextDelay());
            point = -999;
        }
    }

    // ฟังก์ชันระบบนับคะแนน
    void CountPoint()
    {
        // เช็ก NPC วนเรื่อยๆทุกตัว
        foreach (var h in Humans)
        {
           if(h.isPhase2 != lastPhase[h])
        {
           if(!h.isPhase2)
            {
                point += 1;
                Debug.Log("point = " + point);
            }
            else
            {
                point -= 1;
                Debug.Log("point = " + point);
            }

            point = Mathf.Clamp(point, 0, numberOfHumans);

            lastPhase[h] = h.isPhase2;
        } 
        }
    }

    // ฟังก์ชันหน่วงเวลาก่อนเปลี่ยนด่าน
    IEnumerator NextDelay()
    {
        yield return new WaitForSeconds(delay);

        FindObjectOfType<SceneFade>().ChangeScene("Level2");
    }

}
