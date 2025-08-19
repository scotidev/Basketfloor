using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Transform playerPosition;
    public float yKillzone = -3;
    void Start()
    {
        
    }

    void Update()
    {
        if (playerPosition.position.y < yKillzone)
        {
            SceneManager.LoadScene("MainScene");
        }
    }
}
