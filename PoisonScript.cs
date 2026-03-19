using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PoisonScript : MonoBehaviour
{

    public PlayerHealth ph;
    float tickTime;
    bool inCircle;

    // Start is called before the first frame update
    void Start()
    {
        tickTime = 0.75f;
        inCircle = false;
    }

    // Update is called once per frame

    public bool canScale;
    void Update()
    {
        if (Input.GetKey(KeyCode.Q) && canScale)
        {
            canScale = false;

            Vector3 currentScale = transform.localScale;

            transform.localScale = new Vector3(currentScale.x * 2.0f, currentScale.y, currentScale.z * 2.0f);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == ph.gameObject)
        {
            inCircle = true;

            StartCoroutine(poisonTick());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == ph.gameObject)
        {
            inCircle = false;
        }
    }

    IEnumerator poisonTick()
    {
        while (inCircle)
        {
            ph.takeDamage(1);
            for (double brek = tickTime; brek > 0; brek = brek - 0.05f)
            {
                yield return new WaitForSeconds(0.05f);
                if (!inCircle)
                {
                    break;
                }
            }
        }
    }
}
