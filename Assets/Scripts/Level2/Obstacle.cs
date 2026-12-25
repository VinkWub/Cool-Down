using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip deadSound;

    // ฟังก์ชันตรวจจับการชนของ GameObject
    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            audioSource.PlayOneShot(deadSound);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
