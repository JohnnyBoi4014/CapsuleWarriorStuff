using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleporterScript : MonoBehaviour
{

    public GameManager manager;
    public LocationScript location;
    public LocationScript location2;

    public int ranGenerator = 1;

    public UpgradeLocationScript uls;
    public UpgradeButtonScript b1;
    public UpgradeButtonScript b2;
    public UpgradeButtonScript b3;

    // Start is called before the first frame update
    void Start()
    {
        ranGenerator = Random.Range(1, 3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {

            if (manager.lvlCount == 3)
            {
                SceneManager.LoadScene(2);
            }
            else
            {

                other.gameObject.transform.position = uls.gameObject.transform.position;
                
                StartCoroutine(waitForChange(other));
                /*if (ranGenerator == 1 && location.isUsed == false)
                {
                    other.transform.position = location.gameObject.transform.position;
                    location.isUsed = true;
                } else if (ranGenerator == 2 && location2.isUsed == false)
                {
                    other.transform.position = location2.gameObject.transform.position;
                    location2.isUsed = true;
                }
                else
                {
                    if (location.isUsed == false)
                    {
                        other.transform.position = location.gameObject.transform.position;
                        location.isUsed = true;
                    }
                    else if (location2.isUsed == false)
                    {
                        other.transform.position = location2.gameObject.transform.position;
                        location2.isUsed = true;
                    }
                }
                manager.lvlCount++;
                other.gameObject.GetComponent<PlayerHealth>().playerMaxHP += 3;
                other.gameObject.GetComponent<PlayerHealth>().playerMaxShield += 2;

                other.gameObject.GetComponent<PlayerHealth>().playerHP += 3;
                other.gameObject.GetComponent<PlayerHealth>().playerShield += 2;*/
            }
        }
    }

    IEnumerator waitForChange(Collider other)
    {
        while (uls.didUpgrade == false)
        {
            yield return null;
        }

        if (ranGenerator == 1 && location.isUsed == false)
        {
            other.transform.position = location.gameObject.transform.position;
            location.isUsed = true;
        }
        else if (ranGenerator == 2 && location2.isUsed == false)
        {
            other.transform.position = location2.gameObject.transform.position;
            location2.isUsed = true;
        }
        else
        {
            if (location.isUsed == false)
            {
                other.transform.position = location.gameObject.transform.position;
                location.isUsed = true;
            }
            else if (location2.isUsed == false)
            {
                other.transform.position = location2.gameObject.transform.position;
                location2.isUsed = true;
            }
        }
        manager.lvlCount++;
        other.gameObject.GetComponent<PlayerHealth>().playerMaxHP += 3;
        other.gameObject.GetComponent<PlayerHealth>().playerMaxShield += 2;

        other.gameObject.GetComponent<PlayerHealth>().playerHP += 3;
        other.gameObject.GetComponent<PlayerHealth>().playerShield += 2;
        
        other.gameObject.GetComponent<FirstPersonMovement>().speed += 1;
        other.gameObject.GetComponent<FirstPersonMovement>().runSpeed += 1;
        other.gameObject.GetComponent<FirstPersonMovement>().speedPlaceholder += 1;
        other.gameObject.GetComponent<FirstPersonMovement>().runningPlaceholder += 1;

        uls.change();
        b1.isActivated = false;
        b2.isActivated = false;
        b3.isActivated = false;
    }
}
