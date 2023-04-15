using UnityEngine;
using UnityEngine.UI;

public class WaterDetection : MonoBehaviour
{
    [SerializeField] float airGravity = 1f;
    [SerializeField] Slider oxygenSlider;
    [SerializeField] float oxygenDecreaseRate = 1f;
    [SerializeField] float oxygenIncreaseRate = 40f;

    [SerializeField] float maxOxygenLevel = 100f;
    float oxygenLevel = 100f;
    bool isOnWater = true;

    void Start()
    {

    }

    void FixedUpdate()
    {
        if (isOnWater)
        {
            oxygenLevel = Mathf.Max((oxygenLevel - oxygenDecreaseRate), 0);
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
            GetComponentInParent<Rigidbody2D>().gravityScale = isOnWater ? 0 : airGravity;
        }
    }

    public bool GetIsOnWater()
    {
        return isOnWater;
    }
}
