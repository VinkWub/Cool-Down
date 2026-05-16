using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneFade : MonoBehaviour
{
    public Image fadeImage;
    [SerializeField] float fadeSpeed;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(FadeIn());
    }

    // ฟังก์ชันเรียกเปลี่ยน Scene และ Fade Out
    public void ChangeScene(string sceneName)
    {
    StartCoroutine(FadeOut(sceneName));
    }

    // ฟังก์ชันเฟดจากสีปกติไปโปร่งใส
    IEnumerator FadeIn()
    {
        float alpha = 1f;

        // ลดค่า alpha ไปเรื่อยๆ
        while (alpha > 0)
        {
            alpha -= Time.deltaTime * fadeSpeed;
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(0);
    }

        // ฟังก์ชันเฟดจากโปร่งใสไปดำ
        IEnumerator FadeOut(string sceneName)
    {
        float alpha = 0f;

        // เพิ่มค่า alpha ไปเรื่อยๆ
        while (alpha < 1)
        {
            alpha += Time.deltaTime * fadeSpeed;
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(1);

        SceneManager.LoadScene(sceneName);
}

    // ฟังก์ชันเปลี่ยนค่า alpha ของรูป
    void SetAlpha(float alpha)
    {
        Color c = fadeImage.color;
        c.a = alpha;
        fadeImage.color = c;
    }
}
