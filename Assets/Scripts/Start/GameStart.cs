using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStart : MonoBehaviour
{

    // ฟังก์ชันเปลี่ยนซีน
    public void LoadGame()
    {
        SceneManager.LoadScene("Teach");
    }
}
