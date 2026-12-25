using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AfterTeach : MonoBehaviour
{
    [SerializeField] private float timeMenage;
    void Start()
    {
        StartCoroutine(teach());
    }

    // ฟังก์ชันหน่วงเวลาก่อนเปลี่ยนซีน
    IEnumerator teach()
    {
        yield return new WaitForSeconds(timeMenage);
        SceneManager.LoadScene("Level1");
    }
}
