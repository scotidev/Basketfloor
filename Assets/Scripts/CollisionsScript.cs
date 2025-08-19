using UnityEngine;

public class CollisionsScript : MonoBehaviour
{
    public Texture tennisBall;
    public CollectItem collectItem;

    private void OnCollisionEnter(Collision collision)
    {
        GameObject other = collision.gameObject;

        Renderer rend = other.GetComponent<Renderer>();
        BallChecked ballCheck = other.GetComponent<BallChecked>();

        if (rend != null && tennisBall != null && ballCheck != null && other.tag == "CollisionBall")
        {
            if (ballCheck.isPainted == false)
            { 
                rend.material.mainTexture = tennisBall;
                ballCheck.isPainted = true;

                collectItem.checkIfBallsArePainted();
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        GameObject other = collision.gameObject;

        if (other.GetComponent<BrokenFloor>() != null)
        {
            BrokenFloor brokenFloor;
            brokenFloor = other.GetComponent<BrokenFloor>();

            brokenFloor.losesHP();
        }
    }
}
