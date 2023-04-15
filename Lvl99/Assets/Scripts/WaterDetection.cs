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
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Water")
        {
            isOnWater = !isOnWater;
            Debug.Log(isOnWater);
            GetComponentInParent<Rigidbody2D>().gravityScale = isOnWater ? 0 : airGravity;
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
}
