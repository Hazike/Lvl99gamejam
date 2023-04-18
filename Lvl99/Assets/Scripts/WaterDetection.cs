using System;
using UnityEngine;
using UnityEngine.UI;

public class WaterDetection : MonoBehaviour
{
    [SerializeField] float airGravity = 1f;
    [SerializeField] Slider oxygenSlider;
    [SerializeField] float oxygenDecreaseRate = 1f;
    [SerializeField] float boostOxygenDecreaseRate = 5f;
    [SerializeField] float oxygenIncreaseRate = 40f;

    [SerializeField] float maxOxygenLevel = 100f;
    [SerializeField] AudioSource bgSound;
    [SerializeField] AudioSource wavesSound;
    float oxygenLevel = 100f;
    bool isOnWater = true;
    Dolphing dolphing;

    void Start()
    {
        dolphing = FindObjectOfType<Dolphing>().GetComponent<Dolphing>();
    }

    void FixedUpdate()
    {
        if (isOnWater)
        {
            oxygenLevel = dolphing.GetIsBoosting() ? Mathf.Max((oxygenLevel - boostOxygenDecreaseRate), 0) : Mathf.Max((oxygenLevel - oxygenDecreaseRate), 0);
        }
        else
        {
            oxygenLevel = Mathf.Min((oxygenLevel + oxygenIncreaseRate), maxOxygenLevel);
        }
        oxygenSlider.value = oxygenLevel/maxOxygenLevel;
        SetSliderColor();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Water")
        {
            isOnWater = false;
            dolphing.GetComponent<Rigidbody2D>().gravityScale = airGravity;
            bgSound.Pause();
            wavesSound.Play();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Water")
        {
            isOnWater = true;
            dolphing.GetComponent<Rigidbody2D>().gravityScale = 0;
            bgSound.Play();
            wavesSound.Pause();
        }
    }

    public bool GetIsOnWater()
    {
        return isOnWater;
    }

    public float GetOxygenLevel()
    {
        return oxygenLevel;
    }

    void SetSliderColor()
    {
        if (oxygenLevel < 20)
        {
            oxygenSlider.fillRect.GetComponent<Image>().color = Color.red;
        }
        else if (oxygenLevel < 40)
        {
            oxygenSlider.fillRect.GetComponent<Image>().color = Color.yellow;
        }
        else
        {
            oxygenSlider.fillRect.GetComponent<Image>().color = Color.white;
        }
    }
}
