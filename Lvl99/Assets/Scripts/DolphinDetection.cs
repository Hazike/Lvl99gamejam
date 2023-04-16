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
            Debug.Log("OnTriggerEnter2D"); 
            isOnDanger = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            Debug.Log("OnTriggerExit2D");   
            isOnDanger = false;
        }
    }

    public bool GetIsOnDanger()
    {
        return isOnDanger;
    }
}
