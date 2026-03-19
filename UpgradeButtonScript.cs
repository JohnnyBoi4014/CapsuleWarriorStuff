using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeButtonScript : MonoBehaviour
{

    public PlayerHealth ph;
    public bool isActivated = false;

    public int buttonNum;

    public float speedModifyWalk = 5;
    public float speedModifyRun = 9;

    public UpgradeLocationScript uls;
    
    // Start is called before the first frame update
    void Start()
    {
        isActivated = false;
        speedModifyWalk = 5;
        speedModifyRun = 9;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActivated && other.gameObject == ph.gameObject)
        {
            isActivated = true;
            runButton();
        }
    }

    public void runButton()
    {
        if (!(uls.didUpgrade))
        {
            if (buttonNum == 1)
            {
                speedModifyWalk *= 1.25f;
                speedModifyRun *= 1.25f;

                ph.gameObject.GetComponent<FirstPersonMovement>().speed = speedModifyWalk;
                ph.gameObject.GetComponent<FirstPersonMovement>().runSpeed = speedModifyRun;
                ph.gameObject.GetComponent<FirstPersonMovement>().speedPlaceholder = speedModifyWalk;
                ph.gameObject.GetComponent<FirstPersonMovement>().runningPlaceholder = speedModifyRun;

                uls.change();
            }
            if (buttonNum == 2)
            {
                ph.playerMaxShield += 1;
                ph.playerShield += 1;

                uls.change();
            }
            if (buttonNum == 3)
            {
                ph.playerMaxHP += 3;
                ph.playerHP += 3;

                uls.change();
            }
        }
    }
}
