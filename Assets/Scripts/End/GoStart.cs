using UnityEngine;
using UnityEngine.SceneManagement;

public class GoStart : MonoBehaviour
{
    [SerializeField] float delay = 3f;

    void Start()
    {
        Invoke(nameof(LoadScene), delay);
    }

    void LoadScene()
    {
        SceneManager.LoadScene("Start");
    }
}