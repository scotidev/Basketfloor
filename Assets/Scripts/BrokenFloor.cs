using UnityEngine;

public class BrokenFloor : MonoBehaviour
{
    int HP = 4;
    void Start()
    {
        
    }

    void Update()
    {
        if (HP <= 0) {
            Destroy(gameObject);
        }

    }

    public void losesHP()
    {
        HP--;

        if (HP == 3)
        {
            GetComponent<MeshRenderer>().material.color = Color.cyan;
        }
        else if (HP == 2) 
        {
            GetComponent<MeshRenderer>().material.color = Color.yellow;
        }
        else if (HP == 1)
        {
            GetComponent<MeshRenderer>().material.color = Color.red;
        }
    }
}
