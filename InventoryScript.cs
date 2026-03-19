using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryScript : MonoBehaviour
{

    public RawImage slot1;

    public RawImage potionIMG;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.H))
        {
            if (slot1.texture = potionIMG.texture)
            {
                slot1.texture = null;
                this.GetComponent<PlayerHealth>().playerHP = this.GetComponent<PlayerHealth>().playerMaxHP;
            }
        }
    }
}
