using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollectItem : MonoBehaviour
{
    private bool isUnlocked = false;
    void Start()
    {
        GetComponent<Collider>().enabled = false;
        checkIfBallsArePainted();
    }

    public void checkIfBallsArePainted()
    {
        GameObject[] balls = GameObject.FindGameObjectsWithTag("CollisionBall");

        foreach (GameObject ball in balls)
        {
            BallChecked ballCheck = ball.GetComponent<BallChecked>();


            if (ballCheck != null && ballCheck.isPainted == false)
            {
                return;
            }
        }

        isUnlocked = true;
        GetComponent<Collider>().enabled = true;
    }
    

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" && isUnlocked == true)
        {
            Destroy(this.gameObject);
            SceneManager.LoadScene("WinScene");
        }
    }
}
