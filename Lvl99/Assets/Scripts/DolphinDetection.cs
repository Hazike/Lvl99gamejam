using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DolphinDetection : MonoBehaviour
{
    bool isOnDanger = false;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            isOnDanger = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {  
            isOnDanger = false;
        }
    }

    public bool GetIsOnDanger()
    {
        return isOnDanger;
    }
}
