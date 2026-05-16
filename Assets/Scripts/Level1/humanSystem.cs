using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class humanSystem : MonoBehaviour
{
    private Animator humanAnimator;
    public Slider HumanBar;
    public Image fillImage;
    public GameObject TextF;
    [SerializeField] public float limitOfThirst;
    [SerializeField] public float thirstValue;
    [SerializeField] public float reducethirstValue;
    [SerializeField] public float waitTime;

    public float maxThirstValue;
    public float maxLimitValue;

    public bool isPhase2 = true;
    public bool isPlayerHere = false;
    public bool humanStart = false;

    public Movement player;
    public nextLevel Level2;

    void Start()
    {
        humanStart = false;
        StartCoroutine(HumanBarDelay());
        humanAnimator = GetComponent<Animator>();
        humanAnimator.SetBool("Flesh", true);
        maxThirstValue = thirstValue;
        maxLimitValue = limitOfThirst;
        fillImage = HumanBar.fillRect.GetComponent<Image>();
        TextF.SetActive(false);
    }

    void Update()
    {
        // ถ้าเริ่มระบบของ NPC แล้ว ให้ฟังก์ชันระบบค่าความกระหายทำงาน
        if(humanStart)
        {
            thirstyHuman();

        // ถ้าผู้เล่นอยู่ใกล้ NPC แล้วให้ Smoothie แก่ NPC ให้รีเฟรซค่าความกระหายของ NPC
        if (isPlayerHere && player.useSmoothie)
        {
            HumanFresh();
            player.useSmoothie = false;
        }
        }

        
    }

    // ฟังก์ชันระบบค่าความกระหาย
    void thirstyHuman()
    {
        // ถ้าไม่อยู่ในเฟส 2
        if (!isPhase2)
        {
            // ถ้าค่าความความสดชื่นมากกว่า 0 ให้ค่ายังลดเรื่อยๆ และอัปเดตหลอดค่าความกระหาย
            if (thirstValue > 0)
            {
                thirstValue -= reducethirstValue * Time.deltaTime;
                thirstValue = Mathf.Clamp(thirstValue, 0, maxThirstValue);
                HumanBar.value = thirstValue;
            }

            // เมื่อค่าความสดชื่นหมดให้เข้าเฟส 2
            if (thirstValue <= 0.01f)
            {
                EnterPhase2();
                return;
            }
        }
        else
        {
            // ถ้าอยู่ในเฟส 2 ให้ลิมิตค่าความกระหายลดลง และอัปเดตหลอดลิมิตค่าความกระหาย
            if (limitOfThirst > 0)
            {
                limitOfThirst -= reducethirstValue * Time.deltaTime;
                limitOfThirst = Mathf.Clamp(limitOfThirst, 0, maxLimitValue);

                HumanBar.value = limitOfThirst;
            }
            else
            {
                Die();
            }
        }
    }

    // ฟังก์ชันเมื่อตายให้กลับไปเริ่มเล่นใหม่
    void Die()
    {
        Debug.Log("NPC Dead");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ฟังก์ชันให้ NPC เข้าสู่ เฟส 2 ของการกระหายน้ำ
    void EnterPhase2()
    {
        isPhase2 = true;
        limitOfThirst = maxLimitValue;
        HumanBar.maxValue = maxLimitValue;
        HumanBar.value = limitOfThirst;
        fillImage.color = Color.red;
        humanAnimator.SetBool("Flesh", false);
        Debug.Log("Enter Phase 2");
    }

    // ฟังก์ชันให้ NPC กลับมาสดชื่น
    void HumanFresh()
    {
        isPhase2 = false;
        thirstValue = maxThirstValue;
        limitOfThirst = maxLimitValue;
        HumanBar.maxValue = maxThirstValue;
        HumanBar.value = thirstValue;
        fillImage.color = new Color(122f / 255f, 220f / 255f, 255f / 255f);
        humanAnimator.SetBool("Flesh", true);
        Debug.Log("Refreshed");
    }
    
    // ฟังก์ชันตรวจจับการชนของ Player กับ GameObject ที่เป็น Trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerHere = true;
            TextF.SetActive(true);
        }
    }

    // ฟังก์ชันตรวจจับ Player เมื่อไม่ชน GameObject
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerHere = false;
            TextF.SetActive(false);
        }
    }

    // ฟังก์ชันแสดงแถบค่าความกระหายของ NPC
    IEnumerator HumanBarDelay()
    {
        yield return new WaitForSeconds(waitTime);
        humanStart = true;
        EnterPhase2();
    }
}